using AdIns.Core.Filter;
using AdIns.Core.Service;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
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

namespace AdIns.Template.API.Controllers.CamundaApril2025
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FoodOrder_AaronController : Controller
    {
        public readonly IFoodOrderTrService iFoodOrderTrService;
        private readonly WorkflowService iWorkflowService;
        public readonly NewWorkflowService iNewWorkflowService;

        public FoodOrder_AaronController(IFoodOrderTrService iFoodOrderTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iFoodOrderTrService = iFoodOrderTrService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        #region Add
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddFoodOrder([FromBody] ReqAddFoodOrderObj dto)
        {
            #region PROCESS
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

                #region CREATE WF
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("Order", new { FoodOrderId = order.FoodOrderId, FoodType = order.FoodType });

                CreateInstanceModel createInstanceModel = new()
                {
                    ProcessKey = CommonConstant.PROCESS_KEY,
                    OfficeCode = CommonConstant.OFFICE_CODE,
                    RoleCode = CommonConstant.ROLE_CODE,
                    TransactionNo = order.FoodOrderId.ToString(),
                    WorkflowParameters = new Dictionary<string, object>() { { "FoodOrderId", order.FoodOrderId }, { "FoodType", order.FoodType } }
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                #endregion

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
            #endregion
                        
        }
        #endregion

        #region Update

        #region UpdateFoodOrderStatus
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
        #endregion

        #region UpdateFoodOrderByStatusName
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateFoodOrderByStatusName(long id, string statusName)
        {
            #region PROCESS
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
                    ex.Message
                })
                {
                    StatusCode = 500
                };
            }
            #endregion
        }
        #endregion

        #region UpdateIsPaid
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
                    ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
        #endregion

        #endregion

    }
}
