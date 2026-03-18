using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.General;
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
        private readonly IReservationTrService iReservationTrService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ReservationController(IReservationTrService iReservationTrService, 
            IReservationTrObService iReservationTrObService,
            NewWorkflowService iNewWorkflowService)
        {
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddReservationObj request)
        {
            ResReservationObj reservationData = await iReservationTrService.AddReservation(request);
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("reservationIdNo", reservationData.ReservationIdNo);
                WorkflowParameter.Add("checkInDt", reservationData.CheckInDt);
                WorkflowParameter.Add("roomNo", request.RoomNo);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_HouseKeepingTask_CAM_Dhitan",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "HouseKeeping Task added successfully!",
                    Data = request
                })
                {
                    StatusCode = 200
                };
            } catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An Error Occured!",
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
        public async Task<ActionResult> ReturnChangeHouseKeepingStatus(string taskId)
        {
            CompleteTaskModel statusChange = new CompleteTaskModel()
            {
                TaskId = taskId,
            };

            await iNewWorkflowService.CompleteTask(statusChange);

            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqEditReservationObj request)
        {
            ResReservationObj reservationData = await iReservationTrService.EditReservation(request);
            return new JsonResult(reservationData);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteReservation(ReqByIdObj request)
        {
            await iReservationTrService.DeleteReservation(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration_Dhitan(ReqByIdNoObj request)
        {
            await iReservationTrService.DeleteHouseKeepingReservation(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationByReservationId(ReqByIdObj request)
        {
            ResReservationObj res = await iReservationTrObService.GetReservationByReservationIdForEdit(request);
            return new JsonResult(res);
        }
    }
}
