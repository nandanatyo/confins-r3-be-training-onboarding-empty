using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.reservation;
using AdIns.Template.DTO.Request.task;
using AdIns.Template.DTO.Response.reservation;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ResponseSuccessObj = AdIns.Journal.DataModel.Generic.ResponseSuccessObj;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : Controller
    {
        private readonly IReservationTrService iReservationTrService;
        private readonly NewWorkflowService iNewWorkflowService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationController(IReservationTrService iReservationTrService, NewWorkflowService iNewWorkflowService,
            IIntegrationService iIntegrationService, IConfiguration iConfiguration)
        {
            this.iReservationTrService = iReservationTrService;
            this.iNewWorkflowService = iNewWorkflowService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Add(ReqAddReservationObj req)
        {
            await iReservationTrService.AddReservation(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> Edit(ReqEditReservationObj req)
        {
            await iReservationTrService.EditReservation(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDetailByReservationIdNo(GetByCodeObj req)
        {
            ResListReservationObj response = await iReservationTrService.GetReservationDetailByReservationIdNo(req);

            return new JsonResult(response);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDetailByReservationId(ReqByIdObj req)
        {
            ResListReservationObj response = await iReservationTrService.GetReservationDetailByReservationId(req);

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHouseKeepingForCamunda(ReqAddHouseKeepingHouseObj req)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();

                WorkflowParameter.Add("HouseKeepingTaskId", req.HouseKeepingTaskId);
                WorkflowParameter.Add("ReservationIdNo", req.ReservationIdNo);
                WorkflowParameter.Add("RoomNo", req.RoomNo);
                WorkflowParameter.Add("IsFinished", req.IsFinished);
                WorkflowParameter.Add("CheckInDate", req.CheckInDate);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "HouseKeeping_Nathan",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };

                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Housekeeping task created successfully",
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
                    Message = "An error occurred while processing housekeeping task.",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> ReturnChangeMouReview(ReqFinishHouseKeepingObj req)
        {
            CompleteTaskModel resumeworkflow = new CompleteTaskModel()
            {
                TaskId = req.WfTaskListId,
                ReturnValue = CommonConstant.TEXT_TRUE
            };

            await iNewWorkflowService.CompleteTask(resumeworkflow);

            return new JsonResult(new ResponseSuccessObj());
        }

        [HttpPost("DeleteHouseKeepingTaskViaIntegration_Nathan")]
        public async Task<IActionResult> DeleteHK(GetByCodeObj req)
        {
            await iReservationTrService.DeleteHouseKeepingTaskViaIntegration_Nathan(req);
            return Ok(new { status = "Success", message = "Message sent to RabbitMQ" });
        }


    }
}