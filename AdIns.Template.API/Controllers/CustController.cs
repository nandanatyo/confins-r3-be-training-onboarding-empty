using AdIns.Core.Filter;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1.0")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CustController : ControllerBase
    {
        private readonly ICustTrObService iCustTrObService;
        public CustController(ICustTrObService iCustTrObService)
        {
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> test()
        {
            string response = iCustTrObService.test().Result;

            return new JsonResult(response);
        }
        [Route("[action]")]
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Test2()
        {
            var apiVersion = HttpContext.GetRequestedApiVersion();
            Console.WriteLine($"[DEBUG] Version requested: {apiVersion}");
            return Ok("success");
        }
    }
}
