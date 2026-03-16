using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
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
    public class ReservationController : Controller
    {
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IReservationTrService iReservationTrService;
        public ReservationController(IReservationTrObService iReservationTrObService,
             IReservationTrService iReservationTrService)
        {
            this.iReservationTrObService = iReservationTrObService;
            this.iReservationTrService = iReservationTrService;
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
    }
}
