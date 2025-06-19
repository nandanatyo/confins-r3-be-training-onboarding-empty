using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_KristaniaController : Controller
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public FoodOrder_KristaniaController(IFoodOrderTrService iFoodOrderTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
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
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("FoodOrderId", order.FoodOrderId);
                WorkFlowParameter.Add("FoodType", order.FoodType);

                CreateInstanceModel createInstanceModel = new()
                {
                    ProcessKey = Common.CommonConstant.PROCESS_KEY_ORDER_MANAGEMENT,
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = WorkFlowParameter
                };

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
        public async Task<JsonResult> UpdateFoodOrderByStatusName(long id, string statusName)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(id, statusName);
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
        public async Task<JsonResult> UpdateIsPaid(long id)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateIsPaidAsync(id);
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
