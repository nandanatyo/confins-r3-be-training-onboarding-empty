using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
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
        private readonly IRefAddrTrObService irefAddrTrObService;
        private readonly IRefAddrTrService irefAddrTrService;

        public RefAddrController(IRefAddrTrObService irefAddrTrObService, IRefAddrTrService irefAddrTrService)
        {
            this.irefAddrTrObService = irefAddrTrObService;
            this.irefAddrTrService = irefAddrTrService;
        }   

        [Route("action")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await irefAddrTrService.AddRefAddr(req);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}
