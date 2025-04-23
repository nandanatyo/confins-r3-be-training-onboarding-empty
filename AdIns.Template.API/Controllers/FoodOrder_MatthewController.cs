using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Request.Workflow;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.FoodOrder;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_MatthewController : Controller
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        public readonly NewWorkflowService newWfSvc;
        public readonly WorkflowService workflowService;

        public FoodOrder_MatthewController(IFoodOrderTrService iFoodOrderTrService, WorkflowService workflowService, NewWorkflowService newWorkflowService)
        {
            this.iFoodOrderTrService = iFoodOrderTrService;
            this.workflowService = workflowService;
            this.newWfSvc = newWorkflowService;
        }

        

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddFoodOrder([FromBody] ReqAddFoodOrderObj req)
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
                var order = await iFoodOrderTrService.AddFoodOrderAsync(req);
                //return new JsonResult(new
                //{
                //    Success = true,
                //    Message = "Order added successfully",
                //    Data = order
                //})
                //{
                //    StatusCode = 200
                //};
                CreateInstanceModel model = new CreateInstanceModel()
                {
                    ProcessKey = "jagoancafe_matthew",
                    TransactionNo = "test123",
                    OfficeCode = "HO",
                    WorkflowParameters = new Dictionary<string, object>()
                {
                    {"FoodOrderId", order.FoodOrderId },
                    {"FoodType", order.FoodType }
                }
                };
                await newWfSvc.CreateWorkflow(model);
                return new JsonResult(new ResponseSuccessObj());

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
