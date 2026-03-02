using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Cust;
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
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrService iShippingTrService;

        public ShippingController(IShippingTrService iShippingTrService)
        {
            this.iShippingTrService = iShippingTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShipping(ReqAddShippingObj request)
        {
            Shipping res = await iShippingTrService.AddShipping(request);
            return new JsonResult(res);
        }                                                        
    }
}
