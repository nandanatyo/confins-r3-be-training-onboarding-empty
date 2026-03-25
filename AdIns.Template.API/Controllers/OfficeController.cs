using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Google.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService iOfficeTrObService;

        public OfficeController(IOfficeTrObService iOfficeTrObService)
        {
            this.iOfficeTrObService = iOfficeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllMainOffice()
        {
            var result = await iOfficeTrObService.GetMainBranch();

            return new JsonResult(new ResMainOfficeListObj
            {
                ListOffice = result
            });
        }
    }
}
