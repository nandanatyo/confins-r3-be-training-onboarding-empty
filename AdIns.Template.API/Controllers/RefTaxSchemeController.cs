using AdIns.Core.Filter;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefTaxSchemeController : Controller
    {
        private readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public RefTaxSchemeController(IRefTaxSchemeTrObService iRefTaxSchemeTrObService)
        {
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }


        [Route("GetEmployeeByEmployeeCode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefTaxSchemeByContractStatus(ReqByStatusObj req)
        {
            ResListRefTaxSchemeObj res = await iRefTaxSchemeTrObService.GetRefTaxSchemeByContractStatus(req);
            return new JsonResult(res);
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
