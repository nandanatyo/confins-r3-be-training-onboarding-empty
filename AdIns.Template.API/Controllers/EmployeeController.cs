using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeController(IEmployeeTrService iEmployeeTrService, 
            IEmployeeTrObService iEmployeeTrObService,
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration,
            NewWorkflowService iNewWorkflowService)
        {
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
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
        public async Task<JsonResult> GetEmployeeById(ReqByIdObj req)
        {
            var res = await iEmployeeTrObService.GetEmployeeById(req.id);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteAttendance(ReqDeleteAttendanceObj request)
        {
            try
            {
                await iEmployeeTrService.ResignEmployee(request.EmployeeNo);

                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("EmployeeNo", request.EmployeeNo);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Exam_Delete_Attandance_CAM_Nathan",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter
                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Delete Successfully",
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