using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrObService iShippingTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ShippingController(IShippingTrObService iShippingTrObService, NewWorkflowService iNewWorkflowService)
        {
            this.iShippingTrObService = iShippingTrObService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetShippingByOrderHNo(ReqByCodeObj req)
        {
            ResShippingObj res = await iShippingTrObService.GetShippingByOrderHNo(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda(ReqAddShippingObj request)
        {
            try
            {
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("OrderHId", request.OrderHId);
                WorkFlowParameter.Add("ShippingStat", request.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()

                {

                    ProcessKey = "Add_Shipping_Camunda",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),

                    WorkflowParameters = WorkFlowParameter

                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping added successfuly.",
                    Data = request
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
    }
}
