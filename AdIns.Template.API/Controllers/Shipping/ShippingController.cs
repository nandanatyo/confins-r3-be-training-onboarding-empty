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
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Request.Shipping;

namespace AdIns.Template.API.Controllers.Shipping
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrService iShippingTrService;

        public ShippingController(IShippingTrService _iShippingTrService)
        {
            this.iShippingTrService = _iShippingTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShipping(ReqAddShippingObj request)
        {
            await iShippingTrService.AddShipping(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

