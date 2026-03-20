using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Responses.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrService iReservationTrService;
        private readonly IReservationTrObService iReservationTrObService;

        public ReservationController(IReservationTrService iReservationTrService,
            IReservationTrObService iReservationTrObService)
        {
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
        }

        // ADD RESERVATION
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddEditReservationObj req)
        {
            var result = await iReservationTrService.AddReservation(req);
            return new JsonResult(result);
        }

        // EDIT RESERVATION
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqAddEditReservationObj req)
        {
            var result = await iReservationTrService.EditReservation(req);
            return new JsonResult(result);
        }

        // DELETE RESERVATION
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteReservation(ReqDeleteReservationObj req)
        {
            await iReservationTrService.DeleteReservation(req.ReservationId);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationByReservationId(ReqByIdObj req)
        {
            ResReservationObj response = await iReservationTrObService.GetReservationByReservationId(req);
            
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteHouseKeepingTaskViaIntegration_RichardC(ReqDeleteHouseKeepingObj request)
        {
            await iReservationTrService.DeleteHouseKeepingTaskViaIntegration_RichardC(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}