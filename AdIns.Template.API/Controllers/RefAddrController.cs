using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrService iRefAddrTrService;
        private readonly IRefAddrTrObService iRefAddrTrObService;
        public RefAddrController(IRefAddrTrService iRefAddrTrService, IRefAddrTrObService iRefAddrTrObService)
        {
            this.iRefAddrTrService = iRefAddrTrService;
            this.iRefAddrTrObService = iRefAddrTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj request)
        {
            await iRefAddrTrService.AddRefAddr(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
