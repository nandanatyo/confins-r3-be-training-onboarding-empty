using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.DTO.Response.Reservation;
using AdIns.Template.DTO.Response.Room;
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
    public class ReservationController : ControllerBase
    {
        
        private readonly IReservationTrObService iReservationTrObService;
        private readonly IReservationTrService iReservationTrService;

        public ReservationController(IReservationTrObService iReservationTrObService, IReservationTrService iReservationTrService)
        {
            this.iReservationTrObService = iReservationTrObService;
            this.iReservationTrService = iReservationTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddReservationAndRS(ReqAddReservationAndRSObj req)
        {
            await iReservationTrService.AddReservationAndRS(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> EditReservationAndRS(ReqAddReservationAndRSObj req)
        {
            await iReservationTrService.EditReservationAndRS(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetReservationDetailsByResNo(ReqByNameObj req)
        //{
        //    ResListRoomServiceObj response = iReservationTrObService.GetReservationDetailsByResNo(req).Result;

        //    return new JsonResult(response);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServiceByResNo(ReqByNameObj req)
        {
            ResListRoomServiceObj response = iReservationTrObService.GetRoomServiceByResNo(req).Result;

            return new JsonResult(response);
        }
    }
}
