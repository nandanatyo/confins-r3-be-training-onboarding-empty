using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.DTO.Response.RefOffice;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefBankController: ControllerBase
    {
        private readonly IRefBankTrObService iRefBankTrObService;

        public RefBankController(IRefBankTrObService refBankTrObService)
        {
            this.iRefBankTrObService = iRefBankTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefBank()
        {
            ResListRefBankObj res = await iRefBankTrObService.GetAllRefBankObj();
            return new JsonResult(res);
        }
    }
}
