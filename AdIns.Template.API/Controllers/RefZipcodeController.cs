using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.Zipcode;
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
    public class RefZipcodeController : ControllerBase
    {
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public RefZipcodeController(IRefZipcodeTrObService refZipcodeTrObService)
        {
            this.iRefZipcodeTrObService = refZipcodeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefZipcode()
        {
            var result = await iRefZipcodeTrObService.GetAll();

            return new JsonResult(new ResRefZipcodeListObj
            {
                ListRefZipcode = result
            });
        }
    }
}
