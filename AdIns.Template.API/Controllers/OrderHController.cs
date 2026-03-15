using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.DTO.Response.OrderH;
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
    public class OrderHController : ControllerBase
    {
        private readonly IOrderHTrObService iOrderHTrObService;
        private readonly IOrderHTrService iOrderHTrService;

        public OrderHController(IOrderHTrObService iOrderHTrObService, IOrderHTrService iOrderHTrService)
        {
            this.iOrderHTrObService = iOrderHTrObService;
            this.iOrderHTrService = iOrderHTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderH(ReqAddOrderHAndOrderDObj req)
        {
            await iOrderHTrService.AddOrderH(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = iOrderHTrObService.GetOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderHById(ReqByIdObj req)
        {
            ResOrderHObj response = iOrderHTrObService.GetOrderHById(req).Result;

            return new JsonResult(response);
        }
    }
}
