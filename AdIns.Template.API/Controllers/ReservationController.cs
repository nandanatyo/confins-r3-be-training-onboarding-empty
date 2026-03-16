using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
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
            this.iReservationTrService = iReservationTrService;
            this.iReservationTrObService = iReservationTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReservation(ReqAddReservationObj request)
        {
            Reservation res = await iReservationTrService.AddReservation(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> EditReservation(ReqEditReservationObj request)
        {
            await iReservationTrService.EditReservation(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDataById(ReqByIdObj request)
        {
            ResReservationDataObj res = await iReservationTrObService.GetReservationDataById(request);
            return new JsonResult(res);
        }
    }
}
