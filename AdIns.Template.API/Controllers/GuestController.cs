using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Room;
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
    public class GuestController : Controller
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
        public async Task<JsonResult> AddGuest(ReqAddGuestObj Req)
        {
            await iGuestTrService.AddGuest(Req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateGuest(ReqEditGuestObj Req)
        {
            await iGuestTrService.UpdateGuest(Req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteGuest(ReqByIdObj Req)
        {
            await iGuestTrService.DeleteGuest(Req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestById(ReqByIdObj req)
        {
            var res = await iGuestTrObService.GetGuestById(req.id);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpGet]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllGuest()
        {
            var res = await iGuestTrObService.GetAllGuest();
            return new JsonResult(res);
        }
    }
}
