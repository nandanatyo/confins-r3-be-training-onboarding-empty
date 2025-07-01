using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Util.Extensions;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/FoodOrder_Abel")]
    [ApiController]
    public class FoodOrderAbelController : Controller
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly NewWorkflowService iNewWorkflowService;

        public FoodOrderAbelController(IFoodOrderTrService iFoodOrderTrService, NewWorkflowService iNewWorkflowService)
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

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "WF_ORDER_FOOD_ABEL",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = new Dictionary<string, object>()
                    {
                        {"FoodType", order.FoodType },
                        {"FoodOrderId", order.FoodOrderId }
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
        public async Task<JsonResult> UpdateFoodOrderStatus(FoodRequest id)
        {
            try
            {
                var result = await iFoodOrderTrService.UpdateOrderStatusAsync(id.id);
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
        public async Task<JsonResult> UpdateFoodOrderByStatusName(FoodRequest req)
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
        public async Task<JsonResult> UpdateIsPaid(FoodRequest req)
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
        public class FoodRequest : BaseRequestObj
        {
            public long id { get; set; }
            public string statusName { get; set; }
        }
    }
}
