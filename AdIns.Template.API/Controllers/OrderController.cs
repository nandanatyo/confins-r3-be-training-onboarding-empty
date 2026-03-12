using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.OrderD;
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
    public class OrderController : Controller

    {
        private readonly IOrderTrObService iOrderTrObService;
        private readonly IOrderTrService iOrderTrService;

        public OrderController(IOrderTrService iOrderTrService, IOrderTrObService iOrderTrObService)
        {
            this.iOrderTrService = iOrderTrService;
            this.iOrderTrObService = iOrderTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderObj req)
        {
            OrderH newOrderH = await iOrderTrService.AddOrderHAndOrderD(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = iOrderTrObService.GetOrderDetailsByOrderNo(req).Result;
            return new JsonResult(response);

        }
    }
}
