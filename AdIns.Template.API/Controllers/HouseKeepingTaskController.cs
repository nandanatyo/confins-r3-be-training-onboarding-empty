using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.Common;
using AdIns.Template.DTO.Request;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ResponseSuccessObj = AdIns.Template.DTO.Response.General.ResponseSuccessObj;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class HouseKeepingTaskController : ControllerBase
    {
        private readonly NewWorkflowService iNewWorkflowService;
        private IHouseKeepingTrService iHouseKeepingTrService;

        public HouseKeepingTaskController(NewWorkflowService newWorkflowService, IHouseKeepingTrService iHouseKeepingTrService)
        {
            this.iNewWorkflowService = newWorkflowService;
            this.iHouseKeepingTrService = iHouseKeepingTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingTaskForCamunda(ReqAddHouseKeepingTaskObj request)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("ReservationIdNo", request.ReservationIdNo);
                WorkflowParameter.Add("RoomNo", request.RoomNo);
                WorkflowParameter.Add("CheckInDate", request. CheckInDate);
                //WorkflowParameter.Add("Is_Finished", request.Is_Finished);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "HouseKeepingTask_Hardian",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "House Keeping Task Added Succesfully",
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
                    Message = "An Error occured while processing the order",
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
        public async Task<ActionResult> FinishHouseKeepingTask(string taskid)
        {
            //Dictionary<string, object> wfParams = new Dictionary<string, object>()
            //{
            //    {"Is_Finished",true }
            //};

            CompleteTaskModel completeTaskModel = new CompleteTaskModel()
            {
                TaskId = taskid,
                ReturnValue = CommonConstant.TEXT_TRUE
            };

            await iNewWorkflowService.CompleteTask(completeTaskModel);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<ActionResult> DeleteHouseKeepingTask(ReqDeleteHouseKeepingTaskObj req)
        {
            await iHouseKeepingTrService.DeleteHouseKeepingTask(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
