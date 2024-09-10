using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.HolidaySchmD;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class HolidaySchmDController : ControllerBase
    {
        private readonly IHolidaySchmDService iHolidaySchmDService;

        public HolidaySchmDController(IHolidaySchmDService iHolidaySchmDService)
        {
            this.iHolidaySchmDService = iHolidaySchmDService;
        }

        [Route("GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId()
        {
            ResListTotalCountHolidaySchmDObj response = iHolidaySchmDService.GetListTotalCountHolidaySchmDGroupedByHolidaySchmHId().Result;
            return new JsonResult(response);
        }
    }
}
