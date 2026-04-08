using AdIns.Core.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Response.RefBank;
using System.Collections.Generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class RefBankController : ControllerBase
    {
        private readonly IRefBankTrObService _obService;

        public RefBankController(IRefBankTrObService _obService)
        {
            this._obService = _obService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefBankDropdown()
        {
            List<DropdownRefBankObj> res = await _obService.GetRefBankDropdown();
            return new JsonResult(res);
        }
    }
}
