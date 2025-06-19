using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using System.Collections.Generic;
using AdIns.Template.Common;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_SiusiuController : ControllerBase
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly NewWorkflowService iNewWorkflowService;

        public FoodOrder_SiusiuController(IFoodOrderTrService iFoodOrderTrService, NewWorkflowService iNewWorkflowService)
        {
            this.iFoodOrderTrService = iFoodOrderTrService;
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

                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("FoodOrderId", new { FoodOrderId = order.RefFoodId });
                WorkFlowParameter.Add("FoodType", new { FoodType = order.FoodType });

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = CommonConstant.PROCESS_KEY_ORDER_MANAGEMENT + "_Siusiu",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = WorkFlowParameter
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
        public async Task<JsonResult> UpdateFoodOrderStatus(long FoodOrderId)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(FoodOrderId);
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
                    Message = ex.Message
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
        public async Task<JsonResult> UpdateFoodOrderByStatusName(long FoodOrderId, string StatusName)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(FoodOrderId, StatusName);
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
                    Message = ex.Message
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
        public async Task<JsonResult> UpdateIsPaid(long FoodOrderId)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateIsPaidAsync(FoodOrderId);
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
                    Message = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
