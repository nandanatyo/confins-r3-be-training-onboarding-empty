using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.order;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.order;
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
        public readonly IOrderTrService iOrderTrService;
        public OrderController(IOrderTrService iOrderTrService)
        {
            this.iOrderTrService = iOrderTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderD(
            ReqAddOrderHAndOrderDObj req)
        {
            OrderH newOrderH = await iOrderTrService.AddOrderHAndOrderD(req);
            return new JsonResult(newOrderH);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = await iOrderTrService.GetOrderDetailsByOrderNo(req);

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOrder(ReqAddOrderHAndOrderDObj req)
        {
            OrderH result = await iOrderTrService.AddEditOrder(req);
            return new JsonResult(result);
        }

    }
}
