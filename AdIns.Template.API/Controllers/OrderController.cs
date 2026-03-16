using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Response.Generic;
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
    public class OrderController : ControllerBase
    {
        private readonly IOrderTrService iOrderTrService;
        private readonly IOrderTrObService iOrderTrObService;

        public OrderController(IOrderTrService iOrderTrService, 
            IOrderTrObService iOrderTrObService)
        {
            this.iOrderTrService = iOrderTrService;
            this.iOrderTrObService = iOrderTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHeaderAndOrderDetailObj request)
        {
            await iOrderTrService.AddOrderHAndOrderD(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOrderHAndOrderD(ReqEditOrderHeaderAndOrderDetailObj request)
        {
            await iOrderTrService.EditOrderHAndOrderD(request);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustId(ReqByIdObj req)
        {
            var listOrderD = await iOrderTrObService.GetListOrderDByCustId(req);
            return new JsonResult(listOrderD);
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
