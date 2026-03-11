using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.guest;
using AdIns.Template.DTO.Response.room;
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
        public readonly IGuestTrObService iGuestTrObService;
        public readonly IGuestTrService iGuestTrService;

        public GuestController(IGuestTrService iGuestTrService, IGuestTrObService iGuestTrObService)
        {
            this.iGuestTrObService = iGuestTrObService;
            this.iGuestTrService = iGuestTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditGuest(ReqAddEditGuestObj req)
        {
            await iGuestTrService.AddEditGuest(req);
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
        public async Task<JsonResult> GetGuestByGuestId(ReqByIdObj req)
        {
            Guest guest = await iGuestTrObService.GetGuestByGuestId(req);

            if (guest == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            ResGuestObj res = new ResGuestObj()
            {
                GuestId = guest.GuestId,
                FullName = guest.FullName,
                Email = guest.Email,
                IdNo = guest.IdNo,
                Phone = guest.Phone,
                IsVip = guest.IsVip,
                Address = guest.Address,
                Zipcode = guest.Zipcode,
                Kecamatan = guest.Kecamatan,
                Kelurahan = guest.Kelurahan,
                City = guest.City
            };
            return new JsonResult(res);
        }
    }
}
