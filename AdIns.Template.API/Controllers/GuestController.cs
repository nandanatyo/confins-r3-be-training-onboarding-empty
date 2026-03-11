using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Room;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Responses.Guest;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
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

        public async Task<JsonResult> GetAllGuest()
        {
            ResListGuestObj res = await iGuestTrObService.GetAllGuest();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetGuestByIdNo(ReqByIdNoObj req)
        {
            Guest g = await iGuestTrObService.GetGuestByIdNo(req);
            ResGuestObj res = new ResGuestObj()
            {
                FullName = g.FullName,
                Email = g.Email,
                IdNo = g.IdNo,
                Phone = g.Phone,
                IsVip = g.IsVip,
                Address = g.Address,
                Zipcode = g.Zipcode,
                Kecamatan = g.Kecamatan,
                Kelurahan = g.Kelurahan,
                City = g.City
            };
            return new JsonResult(res);
        }
    }
}
