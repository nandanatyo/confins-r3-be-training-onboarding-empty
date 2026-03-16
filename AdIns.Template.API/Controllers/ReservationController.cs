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

        // ADD OR EDIT RESERVATION
        [HttpPost("AddAndEditReservation")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResReservationObj>> AddAndEditReservation(ReqAddEditReservationObj req)
        {
            var result = await iReservationTrService.AddAndEditReservation(req);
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