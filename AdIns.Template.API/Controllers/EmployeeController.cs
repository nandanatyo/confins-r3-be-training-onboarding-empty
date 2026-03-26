using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly NewWorkflowService iNewWorkflowService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public EmployeeController(IEmployeeTrObService iEmployeeTrObService,
            IEmployeeTrService iEmployeeTrService, 
            NewWorkflowService iNewWorkflowService, 
            IIntegrationService iIntegrationService,
            IConfiguration iConfiguration
        )
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
            this.iNewWorkflowService = iNewWorkflowService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeCode(req);
            return new JsonResult(res);
        }

        [Route("GetAllEmployees")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployees()
        {
            ResListEmployeeObj res = await iEmployeeTrObService.GetAllEmployees();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndListEmployeeFamilyObj req)
        {
            await iEmployeeTrService.AddEmployeeAndEmployeeFamily(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditEmployeeAndEmployeeFamily(ReqEditEmployeeAndListEmployeeFamilyObj req)
        {
            await iEmployeeTrService.EditEmployeeAndEmployeeFamily(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task AddAttendance(ReqAddAttendance request)
        //{
        //    //Code Here Integration

        //    ReqAddAttendance attendanceData = new ReqAddAttendance

        //    {
        //        EmployeeNo = request.EmployeeNo,
        //        EmployeeName = request.EmployeeName,
        //    };

        //    await iIntegrationService.SendToRabbitMqDirectForTrxLogging(

        //     iConfiguration[CommonConstant.SEND_ATTENDANCE_DATA_ROUTE_KEY], "ex.sendattendance.fanout", "queue_deleteattendance_jasonsw",
        //      new IntegrationRabbitMqHandlerObj()
        //      {
        //          Payload = JsonConvert.SerializeObject(attendanceData, Formatting.None,
        //              new JsonSerializerSettings()
        //              {
        //                  ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //              }),

        //          IntegrationMapCode = "SEND_ATTENDANCE_DATA_JASONSW",
        //          SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
        //          TrxNo = Guid.NewGuid().ToString()
        //      });

        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteAttendance(ReqDeleteAttendance request)
        {
            try
            {
                await iEmployeeTrService.ResignEmployee(request.EmployeeNo);

                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("EmployeeNo", request.EmployeeNo);
                //WorkFlowParameter.Add("EmployeeName", request.EmployeeName);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Delete_Attendance_CAM_JasonSW",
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
