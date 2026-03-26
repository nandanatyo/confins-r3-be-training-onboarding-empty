using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Generic;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using System.Collections.Generic;
using System;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")] 
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeController(
            IEmployeeTrObService iEmployeeTrObService,
            IEmployeeTrService iEmployeeTrService,
            IRefFamilyRelationTrObService iRefFamilyRelationTrObService,
            NewWorkflowService iNewWorkflowService)
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            await iEmployeeTrService.AddEditEmployee(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByCodeObj req)
        {
            await iEmployeeTrService.ResignEmployeeByEmployeeCode(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            var response = await iEmployeeTrObService.GetEmployeeByEmployeeCode(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployeeByOfficeId(ReqByIdObj req)
        {
            var response = await iEmployeeTrObService.GetAllEmployeeByOfficeId(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddAttendance(ReqAddAttendanceObj request)
        {
            await iEmployeeTrService.AddAttendanceDirect(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> TriggerResignCamunda(ReqByCodeObj request)
        {
            try
            {
                // 1. Setup Parameter (Ini yang bakal dibaca sama Camunda jadi ${EmployeeCode})
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("EmployeeCode", request.Code);

                // 2. Bikin Model Instancenya
                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Resign_Employee_RichardChrysander", // Sesuai ID dari Camunda lu
                    OfficeCode = "HO", // Default parameter
                    RoleCode = "SUPUSR", // Default parameter
                    TransactionNo = System.Guid.NewGuid().ToString(), // TrxNo unik
                    WorkflowParameters = WorkflowParameter
                };

                // 3. Tembak ke Engine Camunda
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Camunda workflow triggered successfully!",
                    EmployeeCode = request.Code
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
                    Message = "Waduh error bro",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}