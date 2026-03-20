using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Util.Workflow;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.Interface;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using AdIns.Template.DTO.RabbitMQ;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrService iReservationTrService;
        private readonly IReservationTrObService iReservationTrObService;
        private readonly NewWorkflowService newWorkflowService;
        private readonly IIntegrationService iIntegrationService;
        private readonly IConfiguration iConfiguration;

        public ReservationController(IReservationTrService iReservationTrService, IReservationTrObService iReservationTrObService,
            NewWorkflowService newWorkflowService, IIntegrationService iIntegrationService,
            IConfiguration iConfiguration)
        {
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
            this.newWorkflowService = newWorkflowService;
            this.iIntegrationService = iIntegrationService;
            this.iConfiguration = iConfiguration;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddReservationObj request)
        {
            Reservation res = await iReservationTrService.AddReservation(request);
            try
            {
                Dictionary<string, object> WorkFlowParameter = new Dictionary<string, object>();
                WorkFlowParameter.Add("ReservationIdNo", res.ReservationIdNo);
                WorkFlowParameter.Add("CheckInDt", res.CheckInDt);
                WorkFlowParameter.Add("RoomNo", res.Room.RoomNumber);
                CreateInstanceModel createInstanceModel = new()
                {
                    ProcessKey = "Exercise_HouseKeeping_kel",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkFlowParameter
                };
                await newWorkflowService.CreateWorkflow(createInstanceModel);
                return new JsonResult(new
                {
                    Success = true,
                    Message = "Reservation added successfully",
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
                    Message = "An error occured while processing the reservation.",
                    Error = ex.InnerException.ToString()
                })
                {
                    StatusCode = 500
                };
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqEditReservationObj request)
        {
            await iReservationTrService.EditReservation(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDataById(ReqByIdObj request)
        {
            ResReservationDataObj res = await iReservationTrObService.GetReservationDataById(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> CompleteReservation(string request)
        {
            CompleteTaskModel resumeWorkflow = new CompleteTaskModel()
            {
                TaskId = request,
                ReturnValue = "yay"
            };

            await newWorkflowService.CompleteTask(resumeWorkflow);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task DeleteHouseKeepingTaskViaIntegration_Kelvin(ReqDeleteHouseKeepingTaskObj request)
        {
            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY],
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_EXCHANGE_NAME],
              iConfiguration[CommonConstant.SEND_HOTEL_DATA_ROUTE_KEY],
              new IntegrationRabbitMqHandlerObj()
              {
                  Payload = JsonConvert.SerializeObject(request, Formatting.None,
                      new JsonSerializerSettings()
                      {
                          ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                      }),
                  IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SEND_HOTEL_DATA,
                  SystemFrom = CommonConstant.SYSTEM_FROM_AIT,
                  TrxNo = "SKIBIDI-" + Guid.NewGuid().ToString()
              });
        }
    }
}
