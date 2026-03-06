using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.refaddr;
using AdIns.Template.DTO.Response.Product;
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
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObService iProductTrObService;
        private readonly IProductTrService iProductTrService;

        public ProductController(IProductTrObService iProductTrObService, IProductTrService iProductTrService)
        {
            this.iProductTrObService = iProductTrObService;
            this.iProductTrService = iProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddProduct(ReqAddProductObj req)
        {
            await iProductTrService.AddProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> UpdProduct(ReqUpdProductObj req)
        {
            await iProductTrService.UpdProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DelProduct(ReqDelProductObj req)
        {
            await iProductTrService.DelProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetProductByCode(ReqByCodeObj req)
        {
            ResProductObj res = await iProductTrObService.GetProductByCode(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllProductsByCategoryId(ReqByIdObj req)
        {
            ResProductListObj res = await iProductTrObService.GetAllProductsByCategoryId(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllProductData()
        {
            ResProductListObj res = await iProductTrObService.GetAllProductData();
            return new JsonResult(res);
        }
    }
}
