using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.HouseKeeping;
using AdIns.Template.DTO.Response.generic;
using AdIns.Foundation.Common;
using Microsoft.Extensions.Configuration;
using AdIns.Template.Interface;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class HouseKeepingController : ControllerBase
    {
        private readonly NewWorkflowService iNewWorkflowService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;
        public HouseKeepingController(NewWorkflowService iNewWorkflowService)
        {
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingForCamunda(ReqAddHouseKeepingObj request)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("ReservationIdNo", request.ReservationIdNo);
                WorkflowParameter.Add("CheckInDt", request.CheckInDt);
                WorkflowParameter.Add("RoomNo", request.RoomNo);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                { // ntar pake constant ya, jangan di hardcode
                    ProcessKey = "Add_HouseKeeping_Task_RichardC",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                // tinggal di import aja si ini brok

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Housekeeping added successfully",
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
                    Message = "An error occurred while processing the Housekeeping",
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
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnChangeFinishedValue(string submitObj)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = submitObj,
                ReturnValue = CommonConstant.TEXT_TRUE
            };

            await iNewWorkflowService.CompleteTask(resumeWorkflow);

            return new JsonResult(new ResponseSuccessObj());
        }

        
        
    }
}
