using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.HolidaySchmD;
using AdIns.Template.DTO.Request.HolidaySchmH;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.DTO.Response.HolidaySchmH;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.HolidaySchmH
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class HolidaySchmHController : ControllerBase
    {
        private readonly IHolidaySchmHService  iHolidaySchmHService;

        public HolidaySchmHController(IHolidaySchmHService iHolidaySchmHService)
        {
            this.iHolidaySchmHService = iHolidaySchmHService;
        }
        [Route("GetListActiveHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListActiveHolidaySchmH()
        {
            ResListHolidaySchmHWithoutDetailsObj response = iHolidaySchmHService.GetListActiveHolidaySchmH().Result;
            return new JsonResult(response);
        }
        [Route("GetListEmptyHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListEmptyHolidaySchmH()
        {
            ResListHolidaySchmHWithoutDetailsObj response = iHolidaySchmHService.GetListEmptyHolidaySchmH().Result;
            return new JsonResult(response);
        }

        [Route("GetListHolidaySchmDWithinRangeByHolidaySchmHId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListHolidaySchmDWithinRangeByHolidaySchmHId(ReqGetListRangeOfHolidaySchmD request)
        {
            ResListHolidaySchmDObj response = iHolidaySchmHService.GetListHolidaySchmDWithinRangeByHolidaySchmHId(request).Result;
            return new JsonResult(response);
        }

        

        [Route("AddHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddHolidaySchmH(ReqAddHolidaySchmHObj request)
        {
            ResponseSuccessObj response = iHolidaySchmHService.AddHolidaySchmH(request).Result;
            return new JsonResult(response);
        }
        [Route("AddRangeHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRangeHolidaySchmH(ReqAddRangeHolidaySchmHObj request)
        {
            ResponseSuccessObj response = iHolidaySchmHService.AddRangeHolidaySchmH(request).Result;
            return new JsonResult(response);
        }

        [Route("UpdateHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateHolidaySchmH(ReqUpdateHolidaySchmHobj request)
        {
            ResponseSuccessObj response = iHolidaySchmHService.UpdateHolidaySchmH(request).Result;
            return new JsonResult(response);
        }
        [Route("DeleteHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteHolidaySchmH(ReqDeleteHolidaySchmHObj request)
        {
            ResponseSuccessObj response = iHolidaySchmHService.DeleteHolidaySchmH(request).Result;
            return new JsonResult(response);
        }
        [Route("DeleteNonPublicHolidayExistHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteNonPublicHolidayExistHolidaySchmH()
        {
            ResponseSuccessObj response = iHolidaySchmHService.DeleteNonPublicHolidayExistHolidaySchmH().Result;
            return new JsonResult(response);
        }


        [Route("DeleteRangeHolidaySchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRangeHolidaySchmH(ReqDeleteRangeHolidaySchmHObj request)
        {
            ResponseSuccessObj response = iHolidaySchmHService.DeleteRangeHolidaySchmH(request).Result;
            return new JsonResult(response);
        }
    }
}
