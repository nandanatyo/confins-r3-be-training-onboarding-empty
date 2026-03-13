using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.Reservation;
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

        public ReservationController(IReservationTrService iReservationTrService)
        {
            this.iReservationTrService = iReservationTrService;
        }

        // ADD RESERVATION
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddReservationObj req)
        {
            var result = await iReservationTrService.AddReservation(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // EDIT RESERVATION
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqEditReservationObj req)
        {
            var result = await iReservationTrService.EditReservation(req);
            return new JsonResult(new ResponseSuccessObj());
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
    }
}