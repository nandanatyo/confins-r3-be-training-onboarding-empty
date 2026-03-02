using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.Product;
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
    public class CustController : ControllerBase
    {
        private readonly ICustTrObService _custTrObService;
        private readonly ICustTrService _custTrService;
    
        public CustController(ICustTrObService ICustTrObService, ICustTrService ICustTrService)
        {
            this._custTrObService = ICustTrObService;
            this._custTrService = ICustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            await _custTrService.AddCustAndCustAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
