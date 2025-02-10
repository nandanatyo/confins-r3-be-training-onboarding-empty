using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;

using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IReservationTrService iReservationTrService;

        public ReservationController(IReservationTrService iReservationTrService, IReservationTrObService iReservationTrObService)
        {
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationListByGuestId(ReqByIdObj request)
        {
            List<Reservation> response = iReservationTrObService.GetReservationListByGuestId(request).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServiceByReservationNo(ReqByCodeObj req)
        {
            Reservation response = iReservationTrObService.GetRoomServiceByReservationNo(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServiceByReservationId(ReqByIdObj req)
        {
            RoomService roomService = iReservationTrObService.GetRoomServiceByReservationId(req).Result;

            RoomServiceObj res = new RoomServiceObj()
            {
                ReservationId = roomService.ReservationId,
                ServiceDescr = roomService.ServiceDescr,
                ServiceDt = roomService.ServiceDt,
                ServicePrice = roomService.ServicePrice
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddNewReservation(ReqReservationObj request)
        {
            await this.iReservationTrService.AddNewReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CancelReservation(ReqByReservationIdObj request)
        {
            await this.iReservationTrService.CancelReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqReservationObj request)
        {
            await this.iReservationTrService.EditReservation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDetailByReservationNo(ReqByCodeObj req)
        {
            ResListReservationDetailObj response = iReservationTrObService.GetReservationDetailByReservationNo(req).Result;

            return new JsonResult(response);
        }


    }
}
