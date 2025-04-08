using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.GuestDocumentCheckLog;
using AdIns.Template.DTO.Request.GuestRejection;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Guest;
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
    [Authorize]
    public class GuestController : ControllerBase
    {
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IGuestTrService iGuestTrService;
        private readonly IGuestDocumentCheckLogTrService iGuestDocumentCheckLogTrService;
        private readonly IGuestRejectionTrService iGuestRejectionTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public GuestController(IGuestTrService iGuestTrService, IGuestTrObService iGuestTrObService, IGuestDocumentCheckLogTrService iGuestDocumentCheckLogTrService, IGuestRejectionTrService iGuestRejectionTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iGuestTrObService = iGuestTrObService;
            this.iGuestTrService = iGuestTrService;
            this.iGuestDocumentCheckLogTrService = iGuestDocumentCheckLogTrService;
            this.iGuestRejectionTrService = iGuestRejectionTrService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestById(ReqByIdObj request)
        {
            Guest response = iGuestTrObService.GetGuestById(request).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByIdNo(ReqGuestByIdNoObj request)
        {
            Guest response = iGuestTrObService.GetGuestByIdNo(request).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddNewGuest(ReqGuestObj request)
        {
            var newGuest = await this.iGuestTrService.AddNewGuest(request);

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("Guest", newGuest);

            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = "GuestValidation",
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = "Guest_" + Guid.NewGuid().ToString(),
                WorkflowParameters = WorkflowParameter
            };

            await iNewWorkflowService.CreateWorkflow(createInstanceModel);

            return new JsonResult(new ResponseSuccessObj());
        }

        //[HttpPost]
        //[Route("CreateTestWorkflow")]
        //public async Task<JsonResult> CreateTestWorkflow(BaseRequestObj requestObj)
        //{
        //    CreateInstanceModel camundaCreate = new CreateInstanceModel();
        //    ProcessInfoModel response = new ProcessInfoModel();
        //    camundaCreate.ProcessKey = "ADD_GUEST_PROCESS";
        //    camundaCreate.TransactionNo = "TEST_ADD_" + Guid.NewGuid().ToString();
        //    camundaCreate.OfficeCode = "HO";
        //    camundaCreate.RoleCode = "SUPUSR";

        //    response = await _newWorkflowService.CreateWorkflow(camundaCreate);
        //    return new JsonResult(response);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditGuest(ReqGuestObj request)
        {
            await this.iGuestTrService.EditGuest(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqByIdObj request)
        {
            await iGuestTrService.DeleteGuest(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request)
        {
            await this.iGuestDocumentCheckLogTrService.AddGuestDocumentCheckLog(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuestRejection(ReqGuestRejectionObj request)
        {
            await this.iGuestRejectionTrService.AddGuestRejection(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckGuestIdNumber(ReqGuestByIdNoObj req)
        {
            ResCheckGuestIdNumberObj guest = await iGuestTrService.CheckGuestIdNumber(req);
            ResCheckGuestValidationObj checkGuestIdObj = new ResCheckGuestValidationObj()
            {
                validationCheck = guest.validationCheck,
            };
            return new JsonResult(checkGuestIdObj);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckValidationAndAddGuestDocumentCheckLog(ReqGuestDocumentCheckLogObj request)
        {
            await this.iGuestDocumentCheckLogTrService.CheckValidationAndAddGuestDocumentCheckLog(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        
    }
}
