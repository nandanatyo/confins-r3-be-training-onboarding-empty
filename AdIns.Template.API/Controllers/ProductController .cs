using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Product;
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
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObService iProductTrObService;
        private readonly IProductTrService iProductTrService;

        public ProductController(
            IProductTrObService iProductTrObService,
            IProductTrService iProductTrService)
        {
            this.iProductTrObService = iProductTrObService;
            this.iProductTrService = iProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProductsPost()
        {
            ResListProductByCategoryID response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }

        [Route("action")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddProduct(ReqAddProductObj req)
        {
            await iProductTrService.AddProduct(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("edit")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditProduct(ReqEditProductObj req)
        {
            await iProductTrService.EditProduct(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("delete")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProduct(ReqDeleteProductObj req)
        {
            await iProductTrService.DeleteProduct(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("getById")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductId(ReqByIdObj req)
        {
            var res = await iProductTrObService.GetById(req.Id);
            return new JsonResult(res);
        }

        [Route("GetProductByProductCode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByCode(ReqByCodeObj req)
        {
            var res = await iProductTrObService.GetByCode(req.Code);
            return new JsonResult(res);
        }
    }
}