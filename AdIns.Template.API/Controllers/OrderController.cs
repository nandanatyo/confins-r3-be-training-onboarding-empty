using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.DTO.Request.OrderH;

namespace AdIns.Template.API.Controllers
{

    [Route("v{X-Version:apiVersion}/Order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderTrService orderService;
        private readonly IOrderDTrObService orderDTrObService;

        public OrderController(
            IOrderTrService orderService,
            IOrderDTrObService orderDTrObService)
        {
            this.orderService = orderService;
            this.orderDTrObService = orderDTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = await orderDTrObService.GetOrderDetailsByOrderNo(req);

            return new JsonResult(response);
        }

        [Route("[action]")]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrder(ReqAddOrderHAndListOrderDObj request)
        {
            await orderService.AddOrder(request);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOrderAndProduct(ReqEditOrderAndProductObj req)
        {
            await orderService.EditOrderAndProduct(req);

            return new JsonResult("SUCCESS");
        }
    }
}
