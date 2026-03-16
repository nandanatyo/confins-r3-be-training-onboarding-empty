using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.RoomService;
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
        private readonly IReservationTrService reservationTrService;
        private readonly IReservationTrObService reservationTrObService;
        private readonly IRoomServiceTrObService roomServiceTrObService;    

        public ReservationController(IReservationTrService reservationTrService, 
            IRoomServiceTrObService roomServiceTrObService, IReservationTrObService reservationTrObService)
        {
            this.reservationTrService = reservationTrService;
            this.reservationTrObService = reservationTrObService;
            this.roomServiceTrObService = roomServiceTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddEditReservationObj req)
        {
            await reservationTrService.AddReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqAddEditReservationObj req)
        {
            await reservationTrService.EditReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteReservation(ReqByIdObj req)
        {
            await reservationTrService.DeleteReservation(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservation(ReqByIdObj req)
        {
            ResReservationObj result = await reservationTrObService.GetReservationById(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllReservations()
        {
            ResListReservationObj result = await reservationTrObService.GetAllReservations();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationNo(ReqByNoObj req)
        {
            ResReservationObj result = await roomServiceTrObService.GetRoomServicesByReservationNumber(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationId(ReqByIdObj req)
        {
            ResListRoomServiceObj result = await roomServiceTrObService.GetRoomServicesByReservation(req);
            return new JsonResult(result);
        }
    }
}
