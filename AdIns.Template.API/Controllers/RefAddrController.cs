using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Generic;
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
        private readonly IRefAddrTrService refAddrTrService;

        public RefAddrController(IRefAddrTrService refAddrTrService)
        {
            this.refAddrTrService = refAddrTrService;
        }

        [Route("action")]
        [HttpPost]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await refAddrTrService.AddRefAddr(req);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}