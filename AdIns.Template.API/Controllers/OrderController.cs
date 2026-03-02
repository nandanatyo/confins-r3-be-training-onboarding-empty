using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderTrService _iOrderTrService;
        private readonly IOrderTrObService _iOrderTrObService;
        private readonly IShippingTrService _iShippingTrService;

        public OrderController(IOrderTrService _iorderTrService, IOrderTrObService _iOrderTrObService, IShippingTrService _iShippingTrService)
        {
            this._iOrderTrService = _iorderTrService;
            this._iOrderTrObService = _iOrderTrObService;
            this._iShippingTrService = _iShippingTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> newOrder(ReqAddOrder req)
        {
            await _iOrderTrService.NewOrder(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> OrderShipping(ReqShipOrder req)
        {
            await _iShippingTrService.ShipOrder(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
