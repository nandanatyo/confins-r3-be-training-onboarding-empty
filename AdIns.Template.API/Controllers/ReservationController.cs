using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Reservation;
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

        public ReservationController(IReservationTrService iReservationTrService, IReservationTrObService iReservationTrObService)
        {
            this.iReservationTrObService = iReservationTrObService;
            this.iReservationTrService = iReservationTrService;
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