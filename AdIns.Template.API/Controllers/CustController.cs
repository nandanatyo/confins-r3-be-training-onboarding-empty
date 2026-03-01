using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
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
    public class CustController : Controller
    {
        private readonly ICustTrObService iCustTrObService;
        //private readonly ICustTrService iCustTrService;

        public CustController(
            ICustTrObService iCustTrObService
             )
        {
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var res = await iCustTrObService.GetAllCustDataByCustId(req);

            return new JsonResult(res);
        }
    }
}
