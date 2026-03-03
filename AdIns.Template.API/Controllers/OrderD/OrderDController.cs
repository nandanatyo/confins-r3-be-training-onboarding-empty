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
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;

namespace AdIns.Template.API.Controllers.OrderD
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class OrderDController : ControllerBase
    {
        private readonly IOrderDTrObjService iOrderDTrObjService;
        private readonly IOrderDTrService iOrderDTrService;

        public OrderDController(IOrderDTrObjService _iOrderDTrObjService, IOrderDTrService _iOrderDTrService)
        {
            this.iOrderDTrObjService = _iOrderDTrObjService;
            this.iOrderDTrService = _iOrderDTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustomerId(ReqByIdObj request)
        {
            var result = await iOrderDTrObjService.GetListOrderDByCustomerId(request);
            return new JsonResult(result);
        }
    }
}

