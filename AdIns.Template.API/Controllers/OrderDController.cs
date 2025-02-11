using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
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
    public class OrderDController : ControllerBase
    {
        public readonly IOrderDTrObService iOrderDTrObService;
        public readonly IOrderDTrService iOrderDTrService;

        public OrderDController(IOrderDTrService iOrderDTrService, IOrderDTrObService iOrderDTrObService)
        {
            this.iOrderDTrService = iOrderDTrService;
            this.iOrderDTrObService = iOrderDTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustId(ReqByIdObj req)
        {
            ResListOrderDObj response = iOrderDTrObService.GetListOrderDByCustId(req).Result;

            return new JsonResult(response);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetOrderDByOrderDId(ReqByIdObj req)
        //{
        //    Order_D order_D = iCategoryTrObService.GetCategoryByCategoryId(req).Result;

        //    Req res = new ResCategoryObj()
        //    {
        //        CategoryId = order_D.CategoryId,
        //        CategoryName = order_D.CategoryName,
        //        IsParent = order_D.IsParent,
        //        ParentId = order_D.ParentId
        //    };

        //    return new JsonResult(res);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            await iOrderDTrService.AddOrderHAndOrderD(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            await iOrderDTrService.AddOrderAndProduct(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOrderAndProduct(ReqAddOrderAndProductObj request)
        {
            await iOrderDTrService.EditOrderAndProduct(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
