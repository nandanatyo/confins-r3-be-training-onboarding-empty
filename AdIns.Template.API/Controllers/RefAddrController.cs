using AdIns.Core.Authorization;
using AdIns.Core.Filter;
using AdIns.DataModel.Generic;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.Shipping;

//using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Amazon.SimpleNotificationService.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObServices;
        private readonly IRefAddrTrService iRefAddrTrServices;
        private readonly NewWorkflowService iNewWorkflowService;

        public RefAddrController(IRefAddrTrObService iRefAddrTrObService, IRefAddrTrService iRefAddrTrService, NewWorkflowService newWorkflowService)
        {
            this.iRefAddrTrObServices = iRefAddrTrObService;
            this.iRefAddrTrServices = iRefAddrTrService;
            this.iNewWorkflowService = newWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await iRefAddrTrServices.AddRefAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefAddrTrObServices.GetListKeyValueRefAddressKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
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
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", request.OrderHId);
                WorkflowParameter.Add("ShippingStat", request.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_Shipping_CAM_Hardian",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping Added Succesfully",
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
                    Message = "An Error occured while processing the order",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
