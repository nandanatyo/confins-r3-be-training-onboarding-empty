using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.RefZipcode;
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
    public class RefZipcodeController : ControllerBase
    {
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public RefZipcodeController(IRefZipcodeTrObService iRefZipcodeTrObService)
        {
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRefZipcodes()
        {
            ResListRefZipcodeObj res = await iRefZipcodeTrObService.GetAllRefZipcodes();
            return new JsonResult(res);
        }
    }
}
