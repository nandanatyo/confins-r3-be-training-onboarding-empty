using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderDTrObService iOrderDTrObService;
        private readonly IOrderDTrService iOrderDTrService;
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly IOrderHTrService iOrderHTrService;

        public OrderController(IOrderDTrObService iOrderDTrObService,
            IOrderDTrService iOrderDTrService,
            IOrderHTrObService iOrderHTrObService,
            IOrderHTrService iOrderHTrService)
        {
            this.iOrderDTrObService = iOrderDTrObService;
            this.iOrderDTrService = iOrderDTrService;
            this.iOrderHTrObService = iOrderHTrObService;
            this.iOrderHTrService = iOrderHTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            OrderH newOrderH = await iOrderHTrService.AddOrderHAndOrderD(req);
            return new JsonResult(newOrderH);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = iOrderDTrObService.GetOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);
        }
    }


}
