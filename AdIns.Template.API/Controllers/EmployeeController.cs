using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Generic;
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
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly NewWorkflowService iNewWorkFlowService;

        public EmployeeController(IEmployeeTrService iEmployeeTrService, IEmployeeTrObService iEmployeeTrObService, NewWorkflowService iNewWorkFlowService)
        {
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iNewWorkFlowService = iNewWorkFlowService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndFamilyObj request)
        {
            await iEmployeeTrService.AddEditEmployeeAndFamily(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj request)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeCode(request);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeByEmployeeId(ReqByIdObj request)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeId(request);

            return new JsonResult(res);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeByOfficeCode(ReqByCodeObj request)
        {
            ResListEmployeeForOfficeObj res = await iEmployeeTrObService.GetEmployeeByOfficeCode(request);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeWithoutOfficeId(ReqByIdObj request)
        {
            ResListEmployeeForOfficeObj res = await iEmployeeTrObService.GetEmployeeWithoutOfficeId(request);

            return new JsonResult(res);
        }



        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllEmployee()
        {
            ResAllEmployeeObj res = iEmployeeTrObService.GetAllEmployee().Result;

            return new JsonResult(res);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteAttendanceAndResign(ReqEmployeeCodeForCamundaObj request)
        {
            try
            {
                await iEmployeeTrService.ResignEmployeeAndDeleteAttendance(request);
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("EmployeeNo", request.EmployeeCode);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Resign_Employee_Exam_Darlene",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter
                };
                await iNewWorkFlowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Employee Resigned Successfully",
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
