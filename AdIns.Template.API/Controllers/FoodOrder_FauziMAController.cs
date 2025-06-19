using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using AdIns.Util.Workflow;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Extensions;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using System.Collections.Generic;
using AdIns.Template.DTO.Request.RequestDTO_FerrozioWijaya;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_FauziMAController : ControllerBase
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public FoodOrder_FauziMAController(
            IFoodOrderTrService iFoodOrderTrService,
            WorkflowService iWorkflowService,
            NewWorkflowService iNewWorkflowService
            ) : base()
        {
            this.iFoodOrderTrService = iFoodOrderTrService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddFoodOrder([FromBody] ReqAddFoodOrderObj dto)
        {
            if (!ModelState.IsValid)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                })
                {
                    StatusCode = 400
                };
            }

            try
            {
                var order = await iFoodOrderTrService.AddFoodOrderAsync(dto);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "WF_FOOD_ORDER_FAUZIMA",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = new Dictionary<string, object>()
                    {
                        {"FoodType", order.FoodType },

                    }
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Order added successfully",
                    Data = order
                })
                {
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occurred while processing the order.",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }

        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateFoodOrderStatus(long id)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(id);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Order status updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateFoodOrderByStatusName(AdIns.Foundation.DTO.Request.Workflow.WorkflowApiV2Obj req)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(long.Parse(req.TransactionNo), req.ListValue["StatusName"]);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Order status updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }





        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateIsPaid(AdIns.Foundation.DTO.Request.Workflow.WorkflowApiV2Obj req)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateIsPaidAsync(long.Parse(req.TransactionNo));
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Order status updated successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
