using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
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
        public async Task<JsonResult> GetCustAllDataById(ReqGetCustAllDataObj req)
        {
            
            var res = await iCustTrObService.GetCustAllDataById(req);
            return new JsonResult(res);
        }
    }
}
