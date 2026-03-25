using AdIns.Core.Filter;
using AdIns.Template.DTO.Res.RefZipCode;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefZipcodeController : ControllerBase
    {
        private readonly IRefZipCodeTrObservice iRefZipCodeTrObService;

        public RefZipcodeController(IRefZipCodeTrObservice iRefZipCodeTrObService)
        {
            this.iRefZipCodeTrObService = iRefZipCodeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRefZipCodes()
        {
            ResListRefZipcodeObj res = await iRefZipCodeTrObService.GetAllRefZipCodes();
            return new JsonResult(res);
        }
    }
}
