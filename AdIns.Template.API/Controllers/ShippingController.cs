using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class ShippingController : ControllerBase
    {

        private readonly NewWorkflowService iNewWorkflowService;

        public ShippingController(NewWorkflowService iNewWorkflowService)
        {
            this.iNewWorkflowService = iNewWorkflowService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda (ReqAddShippingObj request)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", request.OrderHId);
                WorkflowParameter.Add("ShippingStat", request.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                { // ntar pake constant ya, jangan di hardcode
                    ProcessKey = "Add_Shipping_CAM_RichardC",
                    OfficeCode = "HO", 
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                // tinggal di import aja si ini brok

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping added successfully",
                    Data = request
                })
                {
                    StatusCode = 200
                };
            }
            catch(Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occurred while processing the shipment",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
