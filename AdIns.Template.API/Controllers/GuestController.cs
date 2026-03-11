using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.guest;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class GuestController : Controller
    {
        private readonly IGuestTrService iGuestTrService;

        public GuestController(IGuestTrService iGuestTrService)
        {
            this.iGuestTrService = iGuestTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Add(ReqAddGuestObj req)
        {
            await iGuestTrService.AddGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> Edit(ReqEditGuestObj req)
        {
            await iGuestTrService.EditGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> Delete(ReqDeleteGuestByIdNoObj req)
        {
            await iGuestTrService.DeleteGuest(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> DeleteById(ReqByIdObj req)
        {
            await iGuestTrService.DeleteGuestById(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetGuestByGuestId(ReqByIdObj req)
        {
            Guest response = iGuestTrService.GetGuestByGuestId(req).Result;
            return new JsonResult(response);
        }
    }
}
