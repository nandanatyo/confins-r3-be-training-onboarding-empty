using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.Common;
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
    public class ReservationController : Controller
    {
        private readonly IReservationTrService iReservationTrService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly NewWorkflowService iNewWorkflowService;
        public ReservationController(NewWorkflowService iNewWorkflowService, IReservationTrObService iReservationTrObService, IReservationTrService iReservationTrService)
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
        public async Task<JsonResult> AddReservation(ReqAddReservationAndRoomServiceObj request)
        {
            await iReservationTrService.AddReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqAddReservationAndRoomServiceObj request)
        {
            await iReservationTrService.EditReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditReservation(ReqAddReservationAndRoomServiceObj request)
        {
            await iReservationTrService.AddEditReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationByReservationNo(ReqByNoObj request)
        {
            ResReservationObj res = iReservationTrObService.GetReservationByReservationNo(request).Result;
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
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
                    ProcessKey = "HouseKeepingTask_Darlene",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "House Keeping Task Added Successfully",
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
                    Message = "An error occurred while processing the task.",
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

        public async Task<ActionResult> ReturnChangeMouReview(string TaskId)
        {
            CompleteTaskModel completeTaskModel = new CompleteTaskModel()
            {
                TaskId = TaskId,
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
        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration_Darlene(ReqDeleteHouseKeepingTaskObj request)
        {
            await iReservationTrService.DeleteHouseKeepingTaskViaIntegration_Darlene(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
