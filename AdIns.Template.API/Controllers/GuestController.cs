using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Guest;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiversion}/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {

        private readonly IGuestTrService iGuestTrService;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestController(IGuestTrService iGuestTrService, IGuestTrObService iGuestTrObService)
        {
            this.iGuestTrService = iGuestTrService;
            this.iGuestTrObService = iGuestTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddGuest(ReqAddEditGuestObj req)
        {
            await iGuestTrService.AddGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> EditGuest(ReqAddEditGuestObj req)
        {
            await iGuestTrService.EditGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteGuest(ReqDeleteGuestObj req)
        {
            await iGuestTrService.DeleteGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllGuests()
        {
            ResGuestListObj response = iGuestTrObService.GetAllGuests().Result;
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetGuestById(ReqByIdObj req)
        {
            ResGuestObj res = await iGuestTrObService.GetGuestById(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByReservationIdNo(ReqByNameObj req)
        {
            ResGuestListObj res = await iGuestTrObService.GetGuestByReservationIdNo(req);
            return new JsonResult(res);
        }

    }
}
