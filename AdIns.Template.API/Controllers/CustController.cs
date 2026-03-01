using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.Interface.TransactionObjectService;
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
        private ICustTrObService iCustTrObService;

        public CustController(ICustTrObService iCustTrObService)
        {
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult>GetAllCustDataByCustId(ReqByIdObj request)
        {
            ResCustObj custData = await iCustTrObService.GetAllCustDataByCustId(request);
            return new JsonResult(custData);
        }
    }
}
