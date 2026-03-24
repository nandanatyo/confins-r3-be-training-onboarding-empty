using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Generic
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefTaxSchemeController: ControllerBase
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

        public async Task<JsonResult> GetAllContractStatus()
        {
            ResListContractStatusObj res = await iRefTaxSchemeTrObService.GetAllContractStatus();
            return new JsonResult(res);
        }
    }
}
