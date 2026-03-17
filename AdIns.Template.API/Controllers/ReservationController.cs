using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.reservation;
using AdIns.Template.DTO.Response.reservation;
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

        public ReservationController(IReservationTrService iReservationTrService)
        {
            this.iReservationTrService = iReservationTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Add(ReqAddReservationObj req)
        {
            await iReservationTrService.AddReservation(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> Edit(ReqEditReservationObj req)
        {
            await iReservationTrService.EditReservation(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDetailByReservationIdNo(GetByCodeObj req)
        {
            ResListReservationObj response = await iReservationTrService.GetReservationDetailByReservationIdNo(req);

            return new JsonResult(response);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetReservationDetailByReservationId(ReqByIdObj req)
        {
            ResListReservationObj response = await iReservationTrService.GetReservationDetailByReservationId(req);

            return new JsonResult(response);
        }
    }
}