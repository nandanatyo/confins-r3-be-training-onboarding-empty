using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Response.RefTaxScheme;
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
    public class RefTaxSchemeController : ControllerBase
    {
        private readonly IRefTaxSchemeService iRefTaxSchemeService;

        public RefTaxSchemeController(IRefTaxSchemeService refTaxSchemeService)
        {
            this.iRefTaxSchemeService = refTaxSchemeService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllContractStatus()
        {
            var result = await iRefTaxSchemeService.GetContractStatus();

            return new JsonResult(new ResContractStatusListObj
            {
                ListContractStatus = result
            });
        }
    }
}
