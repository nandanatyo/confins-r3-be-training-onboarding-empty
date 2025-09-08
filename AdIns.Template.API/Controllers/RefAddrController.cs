using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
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
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObService;
        private readonly IRefAddrTrService iRefAddrTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public RefAddrController(IRefAddrTrObService iRefAddrTrObService, IRefAddrTrService iRefAddrTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iRefAddrTrObService = iRefAddrTrObService;
            this.iRefAddrTrService = iRefAddrTrService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddress()
        {
            ResListRefAddrObj response = iRefAddrTrObService.GetRefAddress().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddressByCode(ReqByCodeObj req)
        {
            RefAddrObj response = iRefAddrTrObService.GetRefAddressByCode(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddress(ReqAddRefAddrObj request)
        {
            await iRefAddrTrService.AddRefAddress(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddressWf(ReqAddRefAddrObj request)
        {

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("RefAddrCode", request.RefAddrCode);
            WorkflowParameter.Add("RefAddrName", request.RefAddrName);


            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_ADD_REF_ADDR,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = Guid.NewGuid().ToString(),
                WorkflowParameters = WorkflowParameter
            };

            await iNewWorkflowService.CreateWorkflow(createInstanceModel);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
