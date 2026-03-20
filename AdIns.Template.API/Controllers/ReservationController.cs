using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.Common;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : Controller
    {
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IReservationTrService iReservationTrService;
        private readonly NewWorkflowService iNewWorkflowService;
        public ReservationController(IReservationTrObService iReservationTrObService,
             IReservationTrService iReservationTrService, NewWorkflowService iNewWorkflowService)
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
        public async Task<JsonResult> AddReservation(ReqAddReservationObj Req)
        {
            await iReservationTrService.AddReservation(Req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqUpdateReservationObj Req)
        {
            await iReservationTrService.UpdateReservation(Req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationByReservationCode(ReqByCodeObj reservationCode)
        {
            var res = await iReservationTrObService
                .GetReservationByReservationCode(reservationCode);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingTask(ReqAddHouseKeepingTaskObj request)
        {
            try
            {
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();

                WorkFlowParameter.Add("ReservationIdNo", request.ReservationIdNo);
                WorkFlowParameter.Add("RoomNo", request.RoomNo);
                WorkFlowParameter.Add("CheckInDt", request.CheckInDt);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {

                    ProcessKey = "ExerciseHouseKeepingJasonsw",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter

                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Add Task Successfully",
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
                    Message = "An error occurred",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }

        [Route("ReturnChangeHourReview")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<ActionResult> ReturnChangeHourReview(string submitObj)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = submitObj,
                ReturnValue = CommonConstant.TEXT_TRUE
            };

            await iNewWorkflowService.CompleteTask(resumeWorkflow);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration(ReqDeleteHouseKeepingTaskObj req)
        {
            await iReservationTrService.DeleteHouseKeepingTaskViaIntegration(req);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
