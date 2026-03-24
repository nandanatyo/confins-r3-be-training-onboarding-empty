using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefTaxSchemeController : Controller
    {
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public RefTaxSchemeController(IRefTaxSchemeTrObService iRefTaxSchemeTrObService)
        {
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRefTaxSchemeByContractStatus(ReqByNameObj req)
        {
            ResListRefTaxSchemeObj res = await iRefTaxSchemeTrObService.GetRefTaxSchemeByContractStatus(req);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRefTaxScheme()
        {
            ResListRefTaxSchemeObj res = await iRefTaxSchemeTrObService.GetAllRefTaxScheme();

            return new JsonResult(res);
        }
    }
}
