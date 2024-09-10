using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IDataProtector _protector;
        public WeatherForecastController(IHttpContextAccessor httpContextAccessor, IDataProtectionProvider provider)
        {
            this.httpContextAccessor = httpContextAccessor;
            this._protector = provider.CreateProtector("adins.protector");
        }

        [Route("Version")]
        [HttpGet]
        //[Authorize]
        public ActionResult<string> Get()
        {
            var appTest = new
            {
                LobCode = "CFNEWCAR",
                OfficeCode = "BONJER",
                Tenor = 24,
                TotalAssetPrice = Convert.ToDecimal(250000000.00)
            };

            return Ok();
        }

        /// <summary>
        /// Sample of Execute Rule
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        [Route("SampleExecute")]
        public async Task<ActionResult> SampleExecuteRule()
        {
            var appTest = new
            {
                LobCode = "CFNEWCAR",
                OfficeCode = "BONJER",
                Tenor = 24,
                TotalAssetPrice = Convert.ToDecimal(250000000.00)
            };

            return Ok();
        }
    }
}
