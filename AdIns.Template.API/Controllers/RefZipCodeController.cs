using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefZipCode;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefZipCodeController : ControllerBase
    {
        private readonly IRefZipCodeTrObService iRefZipCodeTrObService;

        public RefZipCodeController(IRefZipCodeTrObService iRefZipCodeTrObService)
        {
            this.iRefZipCodeTrObService = iRefZipCodeTrObService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefZipCode()
        {
            ResListRefZipCodeObj zipcodes = await iRefZipCodeTrObService.GetAllZipCode();
            return new JsonResult(zipcodes);
        }
    }
}
