using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Guest;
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
    public class GuestController : ControllerBase
    {
        private readonly IGuestTrObService iGuestTrObService;
        private readonly IGuestTrService iGuestTrService;

        public GuestController(IGuestTrObService iGuestTrObService,
            IGuestTrService iGuestTrService)
        {
            this.iGuestTrObService = iGuestTrObService;
            this.iGuestTrService = iGuestTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddAndEditGuest(ReqAddAndEditGuestObj req)
        {
            await iGuestTrService.AddAndEditGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteGuest(ReqDeleteByIdObj req)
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
        public async Task<JsonResult> GetAllGuestsByReservation(ReqByNameObj req)
        {
            ResGuestListObj response = iGuestTrObService.GetAllGuestsByReservation(req).Result;

            return new JsonResult(response);
        }
    }
}
