using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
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
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrService reservationTrService;
        private readonly IReservationTrObService reservationTrObService;
        private readonly IRoomServiceTrObService roomServiceTrObService;
        private readonly NewWorkflowService iNewWorkflowxService;

        public ReservationController(IReservationTrService reservationTrService, 
            IRoomServiceTrObService roomServiceTrObService, IReservationTrObService reservationTrObService, NewWorkflowService iNewWorkflowxService)
        {
            this.reservationTrService = reservationTrService;
            this.reservationTrObService = reservationTrObService;
            this.roomServiceTrObService = roomServiceTrObService;
            this.iNewWorkflowxService = iNewWorkflowxService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddEditReservationObj req)
        {
            await reservationTrService.AddReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingTaskCamunda(ReqAddEditReservationObj req)
        {
            try
            {
                Reservation reservation = await reservationTrService.AddReservation(req);
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("RequestDateTime", req.RequestDateTime);
                WorkflowParameter.Add("ReservationNo", reservation.ReservationIdNo);
                WorkflowParameter.Add("CheckInDt", reservation.CheckInDt);
                WorkflowParameter.Add("RoomNo", req.RoomId);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Exercise_CAM_gilangfh",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowxService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Reservation added succesfully",
                    Data = req
                })
                {
                    StatusCode = 200,
                }
                    ;
            }
            catch (Exception e)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occured while processing the reservation",
                    Error = e.Message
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
        public async Task<ActionResult> ReturnChangeMouReview(string req)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = req,
                ReturnValue = "success"
            };

            await iNewWorkflowxService.CompleteTask(resumeWorkflow);

            return new JsonResult(new ResponseSuccesObj());

        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqAddEditReservationObj req)
        {
            await reservationTrService.EditReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteReservation(ReqByIdObj req)
        {
            await reservationTrService.DeleteReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservation(ReqByIdObj req)
        {
            ResReservationObj result = await reservationTrObService.GetReservationById(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllReservations()
        {
            ResListReservationObj result = await reservationTrObService.GetAllReservations();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationNo(ReqByNoObj req)
        {
            ResReservationObj result = await roomServiceTrObService.GetRoomServicesByReservationNumber(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationId(ReqByIdObj req)
        {
            ResListRoomServiceObj result = await roomServiceTrObService.GetRoomServicesByReservation(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration_gilangfh(ReqByNoObj req)
        {
            await reservationTrService.DeleteHouseKeepingTask(req);
            return new JsonResult(new ResponseSuccesObj());
        }   
    }
}
