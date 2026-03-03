using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Foundation.RefAttr;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObService;
        private readonly IRefAddrTrService iRefAddrTrService;

        public RefAddrController(IRefAddrTrObService refAddrTrObService,
            IRefAddrTrService iRefAddrTrService)
        {
            this.iRefAddrTrObService = refAddrTrObService;
            this.iRefAddrTrService = iRefAddrTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersionAttribute("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddrRefAddObj req)
        {
            await iRefAddrTrService.AddRefAddr(req);
            return new JsonResult(new ResponseSucessObj());
        }
    }
}
