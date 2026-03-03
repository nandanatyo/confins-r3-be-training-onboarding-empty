using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.General;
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
    public class CustController : ControllerBase
    {

        private readonly ICustTrService iCustTrService;
        private readonly ICustTrObService iCustTrObService;

        public CustController(ICustTrService iCustTrService, ICustTrObService iCustTrObService)
        {
            this.iCustTrService = iCustTrService;
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            await iCustTrService.AddCustAndTaskAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetCustDetailAndAddr(ReqByIdObj req)
        {
            await iCustTrService.GetCustomerById(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
