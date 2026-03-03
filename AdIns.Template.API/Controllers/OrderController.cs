using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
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
        public async Task<JsonResult> AddOrderHAndOrderD (ReqAddOrderHAndOrderDObj req)
        {
            OrderH newOrderH = await iOrderTrService.AddOrderHAndOrderD(req);
            return new JsonResult(newOrderH);
        }

    }
}
