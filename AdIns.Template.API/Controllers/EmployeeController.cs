using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.request.attendance;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.general;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrService trService;
        private readonly IEmployeeTrObService trObService;
        private readonly NewWorkflowService iworkflowService;

        public EmployeeController(
            IEmployeeTrService trService,
            IEmployeeTrObService trObService,
            NewWorkflowService iworkflowService)
        {
            this.trService = trService;
            this.trObService = trObService;
            this.iworkflowService = iworkflowService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            await trService.AddEditEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

   
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployee()
        {
            ResEmployeeListObj res = await trObService.GetAll();
            return new JsonResult(res);
        }

      
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await trObService.GetByEmployeeCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetByEmployeeId(ReqByIdObj req)
        {
            ResEmployeeObj res = await trObService.GetByEmployeeId(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByCodeObj req)
        {
            await trService.ResignEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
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
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("EmployeeNo", request.EmployeeNo);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Delete_Attendance_CAM_gilangfh",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter
                };

                await iworkflowService.CreateWorkflow(createInstanceModel);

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

