using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace AdIns.Template.API.Controllers
{
    [Route("api/[controller]")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_FikryController : Controller
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        public readonly NewWorkflowService newWorkflowService;

        public FoodOrder_FikryController(IFoodOrderTrService iFoodOrderTrService, NewWorkflowService newWorkflowService)
        {
            this.iFoodOrderTrService = iFoodOrderTrService;
            this.newWorkflowService = newWorkflowService;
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
                #region START WF

                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("FoodOrderId", order.FoodOrderId);
                WorkflowParameter.Add("FoodType", order.FoodType);

                CreateInstanceModel createInstanceModel = new()
                {
                    ProcessKey = Common.CommonConstant.PROCESS_KEY_ORDER_MANAGEMENT + "_Fikry",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await newWorkflowService.CreateWorkflow(createInstanceModel);
                #endregion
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
        public async Task<JsonResult> UpdateFoodOrderStatus(long foodOrderId)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(foodOrderId);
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
