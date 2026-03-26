using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.Common;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Castle.Core.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public EmployeeController(
            IEmployeeTrService iEmployeeTrService,
            IEmployeeTrObService iEmployeeTrObService,
            NewWorkflowService iNewWorkflowService)

        {
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        // [Decorate(typeof(TransactionHandler))]

        // public async Task DeleteHouseKeepingTask(ReqDeleteHouseKeepingObj req)

        // {

        //     await iIntegrationService.SendToRabbitMqDirectForTrxLogging(

        //       iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY], "ex.HOUSEKEEPINGTASK_TYO", iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY],

        //       new IntegrationRabbitMqHandlerObj()

        //       {

        //           Payload = JsonConvert.SerializeObject(req, Formatting.None,

        //               new JsonSerializerSettings()

        //               {

        //                   ReferenceLoopHandling = ReferenceLoopHandling.Ignore

        //               }),

        //           IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA,

        //           SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
        //           TrxNo = Guid.NewGuid().ToString()
        //       });
        // }


        // ADD EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEmployee(ReqAddEmployeeObj req)
        {
            var result = await iEmployeeTrService.AddEmployee(req);
            return new JsonResult(result);
        }

        // EDIT EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditEmployee(ReqEditEmployeeObj req)
        {
            await iEmployeeTrService.EditEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // GET EMPLOYEE BY ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeById(ReqGetByIdObj req)
        {
            var data = await iEmployeeTrObService.GetEmployeeById(req);

            if (data == null)
            {
                return new JsonResult(new { message = "Employee not found" })
                {
                    StatusCode = 404
                };
            }

            return new JsonResult(data);
        }

        // GET ALL EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployee()
        {
            var list = await iEmployeeTrObService.GetAllEmployee();
            return new JsonResult(list);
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
                //WorkFlowParameter.Add("EmployeeName", request.EmployeeName);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Delete_Attendance_CAM_Kadekntn",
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