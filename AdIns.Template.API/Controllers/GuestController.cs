using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Guest;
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
        private readonly IGuestTrService iGuestTrService;
        private readonly IGuestTrObService iGuestTrObService;

        public GuestController(IGuestTrService iGuestTrService, IGuestTrObService iGuestTrObService)
        {
            this.iGuestTrService = iGuestTrService;
            this.iGuestTrObService = iGuestTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByGuestId(ReqGetByIdObj Req)
        {
            var guest = await iGuestTrObService.GetGuestByGuestId(Req.Id);

            return new JsonResult(guest);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuest(ReqAddGuestObj Req)
        {
            var result = await iGuestTrService.AddGuest(Req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditGuest(ReqEditGuestObj Req)
        {
            var result = await iGuestTrService.EditGuest(Req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqGetByIdObj Req)
        {
            await iGuestTrService.DeleteGuest(Req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}