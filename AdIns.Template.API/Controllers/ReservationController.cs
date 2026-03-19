using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Util.Workflow;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrService iReservationTrService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ReservationController(IReservationTrService iReservationTrService, IReservationTrObService iReservationTrObService, NewWorkflowService iNewWorkflowService)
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
        public async Task<JsonResult> DeleteHouseKeepingTask(ReqDeleteHouseKeepingObj request)
        {
            await iReservationTrService.DeleteHouseKeepingTask(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingForCamunda
    (ReqAddReservationObj request)
        {
            var result = await iReservationTrService.AddReservation(request);
            try
            {

                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("ReservationIdNo", result.ReservationNo);
                WorkflowParameter.Add("RoomNo", result.RoomNumber);
                WorkflowParameter.Add("CheckInDate", result.CheckInDt);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_HouseKeeping_Task_Tyo",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shippig added successfully",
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
                    Message = "An error occured while processing the order.",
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
        public async Task<ActionResult> ReturnHouseKeepingConfirmation(string str)
        {
            CompleteTaskModel resumeworkflow = new CompleteTaskModel()
            {
                TaskId = str,
                ReturnValue = "yay"
            };

            await iNewWorkflowService.CompleteTask(resumeworkflow);

            return new JsonResult(new ResponseSuccessObj());
        }

        // Get By Id
        [HttpPost("GetReservationById")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<IActionResult> GetReservationById(ReqByIdObj req)
        {
            var result = await iReservationTrObService.GetReservationById(req);
            return Ok(result);
        }

        // ADD RESERVATION
        [HttpPost("AddReservation")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResReservationObj>> AddReservation(ReqAddReservationObj req)
        {
            var result = await iReservationTrService.AddReservation(req);
            return Ok(result);
        }

        // EDIT RESERVATION
        [HttpPost("EditReservation")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResReservationObj>> EditReservation(ReqEditReservationObj req)
        {
            var result = await iReservationTrService.EditReservation(req);
            return Ok(result);
        }

        // DELETE RESERVATION
        [HttpPost("DeleteReservation")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> DeleteReservation(ReqDeleteReservationObj req)
        {
            await iReservationTrService.DeleteReservation(req.ReservationId);
            return Ok(new ResponseSuccessObj());
        }
    }
}