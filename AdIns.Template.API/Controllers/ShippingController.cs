using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using VaultSharp.V1.AuthMethods.AWS;

namespace AdIns.Template.API.Controllers
{
    [Route("v{X-Version:apiVersion}/Shipping")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrService shippingService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ShippingController(IShippingTrService shippingService, NewWorkflowService iNewWorkflowService)
        {
            this.shippingService = shippingService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda
    (ReqAddShippingCamObj request)
        {
            try
            {

                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", request.OrderHId);
                WorkflowParameter.Add("ShippingStat", request.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_Shipping_CAM_Tyo",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shippig added successfully",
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
                    Message = "An error occured while processing the order.",
                    Error = ex.Message

                })
                {
                    StatusCode = 500
                };
            }
        }

        [HttpPost]
        public async Task<JsonResult> AddShipping(ReqAddShippingObj request)
        {
            await shippingService.AddShipping(request);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}
