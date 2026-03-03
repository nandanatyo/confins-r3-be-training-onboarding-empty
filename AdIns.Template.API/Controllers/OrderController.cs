using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [Route("v{X-Version:apiVersion}/Order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderTrService orderService;

        public OrderController(IOrderTrService orderService)
        {
            this.orderService = orderService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrder(ReqAddOrderHAndListOrderDObj request)
        {
            await orderService.AddOrder(request);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}
