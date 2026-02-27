using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit.Cryptography;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObjService _iRefAddrTrObjService;
        private readonly IRefAddrTrService _iRefAddrTrService;

        public RefAddrController(IRefAddrTrObjService iRefAddrTrObjService, IRefAddrTrService iRefAddrTrService)
        {
            this._iRefAddrTrObjService = iRefAddrTrObjService;
            this._iRefAddrTrService = iRefAddrTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await _iRefAddrTrService.AddRefAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
