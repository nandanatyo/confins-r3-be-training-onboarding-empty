using System;
using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Category;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Customer;

namespace AdIns.Template.API.Controllers.Product
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustTrObjService iCustTrObjService;
        private readonly ICustTrService iCustTrService;

        public CustomerController(ICustTrObjService _iCustTrObjService, ICustTrService _iCustTrService)
        {
            this.iCustTrObjService = _iCustTrObjService;
            this.iCustTrService = _iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr(ReqCustAndListCustAddrObj request)
        {
            await iCustTrService.AddCustAndCustAddr(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

