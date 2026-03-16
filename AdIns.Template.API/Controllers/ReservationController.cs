using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public ReservationController(IReservationTrObService iReservationTrObService, IReservationTrService iReservationTrService)
        {
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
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
    }
}
