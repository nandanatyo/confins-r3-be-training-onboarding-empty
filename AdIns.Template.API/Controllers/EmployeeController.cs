using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Integration;
using System.Collections.Generic;
using AdIns.DataModel.Workflow.NewModel;
using System;
using AdIns.Util.Workflow;
using System.Collections;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrObService _employeeTrObService;
        private readonly IEmployeeTrService _employeeTrService;
        private readonly NewWorkflowService newWorkflowService;

        public EmployeeController(IEmployeeTrObService employeeTrObService, IEmployeeTrService employeeTrService
            //, WorkflowService newWorkflowService
            , NewWorkflowService newWorkflowService
            )
        {
            this._employeeTrObService = employeeTrObService;
            this._employeeTrService = employeeTrService;
            this.newWorkflowService = newWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeObjByEmployeeCode(ReqByCodeObj request)
        {
            ResEmployeeObj res = await _employeeTrObService.GetEmployeeObjByEmployeeCode(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListEmployeeObjByOfficeCode(ReqByCodeObj request)
        {
            ResListEmployeeOfficeViewObj res = await _employeeTrObService.GetListEmployeeObjByOfficeCode(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj request)
        {
            ResEmployeeObj res = await _employeeTrService.AddEditEmployee(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddAttendance(ReqAddAttendanceObj request)
        {
            await _employeeTrService.AddAttendance(request);
            return new JsonResult(new
            {
                Success = true,
                Message = "Success",
                Data = request
            })
            {
                StatusCode = 200
            };

        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteAttendance(ReqDeleteAttendanceObj request)
        {
            try
            {
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("EmployeeNo", request.EmployeeNo);
                        Hashtable table = new();
                        table.Add("EmployeeNo", request.EmployeeNo);
                        CreateInstanceModel createInstanceModel = new()
                        {
                            ProcessKey = "EXAM_KelvinLihandy",
                            OfficeCode = "HO",
                            RoleCode = "SUPUSR",
                            TransactionNo = System.Guid.NewGuid().ToString(),
                            WorkflowParameters = WorkFlowParameter,
                        };
                        await newWorkflowService.CreateWorkflow(createInstanceModel);
                        //await newWorkflowService.CreateWorkflowInstanceAsync(new AdIns.DataModel.Workflow.ModelWorkflow
                        //{
                        //    pActivityCode = "EXAM_KelvinLihandy",
                        //    pOfficeID = "HO",
                        //    pRoleID = "SUPUSR",
                        //    pTransactionID = System.Guid.NewGuid().ToString(),
                        //    pParameters = table,
                        //}, "https://ait-training-camunda.ad-ins.com/engine-rest/process-definition/key/EXAM_KelvinLihandy/");
                //Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                //WorkFlowParameter.Add("EmployeeNo", request.EmployeeNo);
                //CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                //{
                //    ProcessKey = "EXAM_KelvinLihandy",
                //   OfficeCode = "HO",
                //    RoleCode = "SUPUSR",
                //    TransactionNo = System.Guid.NewGuid().ToString(),
                //    WorkflowParameters = WorkFlowParameter
                //};
                //await newWorkflowService.CreateWorkflow(createInstanceModel);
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
                    Message = "An error occurred.",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> Resign(ReqByCodeObj request)
        {
            await _employeeTrService.Resign(request);
            return new JsonResult(new
            {
                Success = true,
                Message = "Successfully Resigned",
                Data = request
            })
            {
                StatusCode = 200
            };
        }
    }
}
