using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefCurr;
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
    public class RefCurrController: ControllerBase
    {
        private readonly IRefCurrTrObService iRefCurrTrObService;

        public RefCurrController(IRefCurrTrObService refCurrTrObService)
        {
            this.iRefCurrTrObService = refCurrTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefCurr()
        {
            ResListRefCurrObj res = await iRefCurrTrObService.GetAllRefCurrObj();
            return new JsonResult(res);
        }
    }
}
