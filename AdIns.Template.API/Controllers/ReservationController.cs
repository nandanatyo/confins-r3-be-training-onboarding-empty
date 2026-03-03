using System;
using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrService iReservationTrService;

        public ReservationController(IReservationTrService _iReservationTrService)
        {
            this.iReservationTrService = _iReservationTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddReservationAndListRoomServiceObj request)
        {
            await iReservationTrService.AddReservation(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateReservation(ReqUpdateReservationObj request)
        {
            await iReservationTrService.UpdateReservation(request);
            return new JsonResult(new ResSuccessObj());
        }
    }
}

