using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Guest;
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
    public class GuestController : ControllerBase
    {
        private readonly IGuestTrService guestTrService;
        private readonly IGuestTrObService guestTrObService;

        public GuestController(IGuestTrService guestTrService, IGuestTrObService guestTrObService)
        {
            this.guestTrService = guestTrService;
            this.guestTrObService = guestTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuest(ReqAddEditGuestObj req)
        {
            await guestTrService.AddGuest(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditGuest(ReqAddEditGuestObj req)
        {
            await guestTrService.EditGuest(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqByIdObj req)
        {
            await guestTrService.DeleteGuest(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestById(ReqByIdObj req)
        {
            ResGuestObj guest = await guestTrObService.GetGuestById(req);
            return new JsonResult(guest);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllGuests()
        {
            ResGuestListObj guests = await guestTrObService.GetAllGuests();
            return new JsonResult(guests);
        }
    }
}
