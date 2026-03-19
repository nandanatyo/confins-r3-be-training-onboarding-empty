using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.Common;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Reservation;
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
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IReservationTrService iReservationTrService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ReservationController(IReservationTrObService iReservationTrObService, IReservationTrService iReservationTrService, NewWorkflowService iNewWorkflowService)
        {
            this.iReservationTrObService = iReservationTrObService;
            this.iReservationTrService = iReservationTrService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddReservation(ReqAddReservationObj req)
        {
            Reservation res = await iReservationTrService.AddReservation(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> UpdReservation(ReqUpdReservationObj req)
        {
            Reservation res = await iReservationTrService.UpdReservation(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetReservationByReservNo(ReqByCodeObj req)
        {
            ResReservationObj res = await iReservationTrObService.GetReservationByReservNo(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingForCamunda(ReqHouseKeepingObj request)
        {
            try
            {
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("ReservationIdNo", request.ReservationIdNo);
                WorkFlowParameter.Add("RoomNo", request.RoomNo);
                WorkFlowParameter.Add("CheckInDt", request.CheckInDt);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()

                {

                    ProcessKey = "ExerciseHouseKeeping_Deva",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),

                    WorkflowParameters = WorkFlowParameter

                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "House Keeping updated successfuly.",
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnHosueKeeping(string taskid)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = taskid,
                ReturnValue = CommonConstant.TEXT_TRUE
            };

            await iNewWorkflowService.CompleteTask(resumeWorkflow);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration(ReqDelHouseKeepingObj request)
        {
            await iReservationTrService.DeleteHouseKeepingTaskViaIntegration(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
