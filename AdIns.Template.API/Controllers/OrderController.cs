using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order.OrderH;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Order.OrderD;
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
    public class OrderController : ControllerBase
    {
        private readonly IOrderTrService iOrderTrService;
        private readonly IOrderTrObService iOrderTrObService;
        public OrderController(IOrderTrService iOrderTrService, IOrderTrObService iOrderTrObService)
        {
            this.iOrderTrService = iOrderTrService;
            this.iOrderTrObService = iOrderTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOrderHAndOrderD(ReqAddEditOrderHAndOrderDObj request)
        {
            OrderH res = await iOrderTrService.AddEditOrderHAndOrderD(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustId(ReqByIdObj request)
        {
            ResListOrderDObj res = await iOrderTrObService.GetListOrderDByCustId(request);
            return new JsonResult(res);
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
