using System;
using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.BusinessService.TransactionService;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IGuestTrService iGuestTrService;

        public GuestController(IGuestTrService _iGuestTrService)
        {
            this.iGuestTrService = _iGuestTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuest(ReqAddGuestObj request)
        {
            await iGuestTrService.AddGuest(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateGuest(ReqUpdateGuestObj request)
        {
            await iGuestTrService.UpdateGuest(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqDeleteGuestObj request)
        {
            await iGuestTrService.DeleteGuest(request);
            return new JsonResult(new ResSuccessObj());
        }
    }
}

