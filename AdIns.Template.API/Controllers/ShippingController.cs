using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Aliyun.MNS.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrService iShippingTrService;
        private readonly NewWorkflowService iNewWorkflowService;
        public ShippingController(IShippingTrService iShippingTrService, NewWorkflowService iNewWorkflowService)
        {
            this.iShippingTrService = iShippingTrService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShipping(ReqShippingObj req)
        {
            Shipping result = await iShippingTrService.AddShipping(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda(ReqAddShippingObj req)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", req.OrderHId);
                WorkflowParameter.Add("ShippingStat", req.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_Shipping_CAM_gilangfh",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping added succesfully",
                    Data =  req
                })
                {
                    StatusCode = 200,
                }
                    ;
            }
            catch(Exception e) { 
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occured while processing the order",
                    Error = e.Message
                })
                {
                    StatusCode = 500
                };
            }
        }

    }
}
