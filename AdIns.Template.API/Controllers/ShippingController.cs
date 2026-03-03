using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [Route("v{X-Version:apiVersion}/Shipping")]
    [ApiController]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingTrService shippingService;

        public ShippingController(IShippingTrService shippingService)
        {
            this.shippingService = shippingService;
        }

        [HttpPost]
        public async Task<JsonResult> AddShipping(ReqAddShippingObj request)
        {
            await shippingService.AddShipping(request);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}
