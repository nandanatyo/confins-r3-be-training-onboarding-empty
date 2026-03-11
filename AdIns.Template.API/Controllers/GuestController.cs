using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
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
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddGuest(ReqAddGuestObj request)
        {
            Guest res = await iGuestTrService.AddGuest(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> EditGuest(ReqEditGuestObj request)
        {
            await iGuestTrService.EditGuest(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqByIdObj request)
        {
            await iGuestTrService.DeleteGuest(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByIdNo(ReqByNumberObj request)
        {
            Guest res = await iGuestTrObService.GetGuestByIdNo(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByIdNoMapped(ReqByNumberObj request)
        {
            ResGuestObj res = await iGuestTrObService.GetGuestByIdNoMapped(request);
            return new JsonResult(res);
        }
    }
}
