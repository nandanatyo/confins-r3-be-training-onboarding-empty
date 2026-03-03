using System;
using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Category;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Customer;
using AdIns.Template.DTO.Request.OrderH;

namespace AdIns.Template.API.Controllers.OrderH
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class OrderHController : ControllerBase
    {
        private readonly IOrderHTrObjService iOrderHTrObjService;
        private readonly IOrderHTrService iOrderHTrService;

        public OrderHController(IOrderHTrObjService _iOrderHTrObjService, IOrderHTrService _iOrderHTrService)
        {
            this.iOrderHTrObjService = _iOrderHTrObjService;
            this.iOrderHTrService = _iOrderHTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndListOrderD(ReqAddOrderHAndListOrderDObj request)
        {
            await iOrderHTrService.AddOrderHAndOrderD(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

