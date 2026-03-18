using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using AdIns.Template.DTO.Request.housekeeping;
using AdIns.Foundation.Common;
using AdIns.Template.DTO.Response.generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class HouseKeepingController : ControllerBase
    {
        public readonly NewWorkflowService iNewWorkflowService;
        public readonly WorkflowService iWorkflowService;
        public HouseKeepingController(NewWorkflowService iNewWorkflowService, WorkflowService iWorkflowService)
        {
            this.iNewWorkflowService = iNewWorkflowService;
            this.iWorkflowService = iWorkflowService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingFromCamuda(ReqAddHouseKeepingObj req)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("reservationIdNo", req.reservationIdNo);
                WorkflowParameter.Add("roomNo", req.roomNo);
                WorkflowParameter.Add("checkInDt", req.checkInDt);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_HouseKeeping_CAM_FelixStevanus",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "House keeping added successfully.",
                    Data = req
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
                    Message = "An error occured",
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
        public async Task<JsonResult> ReturnHosueKeeping (string taskid)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = taskid,
                ReturnValue = CommonConstant.TEXT_TRUE
            };
            await iNewWorkflowService.CompleteTask(resumeWorkflow);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
