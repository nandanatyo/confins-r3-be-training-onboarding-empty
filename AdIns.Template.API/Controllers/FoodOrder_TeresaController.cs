using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.FoodOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Util.Workflow;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.Common;
using System.Collections.Generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_TeresaController : ControllerBase
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly NewWorkflowService iNewWorkflowService;

        public FoodOrder_TeresaController(IFoodOrderTrService iFoodOrderTrService, NewWorkflowService iNewWorkflowService)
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


                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("FoodOrderId", order.FoodOrderId);
                WorkflowParameter.Add("FoodType", order.FoodType);

                CreateInstanceModel newWorkflowModel = new CreateInstanceModel
                {
                    ProcessKey = CommonConstant.PROCESS_KEY_ORDER_MANAGEMENT + "_Teresa",
                    TransactionNo = order.FoodType + order.FoodOrderId,
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowService.CreateWorkflow(newWorkflowModel);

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
        public async Task<JsonResult> UpdateFoodOrderStatus(ReqByFoodOderIdObj req)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(req.id);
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
        public async Task<JsonResult> UpdateFoodOrderByStatusName(ReqByIdAndStatusNameObj req)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(req.id, req.statusName);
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
        public async Task<JsonResult> UpdateIsPaid(ReqByFoodOderIdObj req)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateIsPaidAsync(req.id);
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
