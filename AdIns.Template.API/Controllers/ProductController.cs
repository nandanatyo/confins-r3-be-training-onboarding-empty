using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddress;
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
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductTrService iProductTrService;
        private readonly IProductTrObService iProductTrObService;

        public ProductController(IProductTrService iProductTrService, IProductTrObService iProductTrObService)
        {
            this.iProductTrService = iProductTrService;
            this.iProductTrObService = iProductTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddProduct(ReqAddProductObj req)
        {
            var addedProduct = await iProductTrService.AddProduct(req);
            return new JsonResult(addedProduct);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProduct(ReqByIdObj req)
        {
            await iProductTrService.DeleteProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditProduct(ReqEditProductObj req)
        {
            await iProductTrService.EditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByCode(ReqByCodeObj req)
        {
            var productData = await iProductTrObService.GetProductByCode(req);
            if(productData == null)
            {
                return new JsonResult(new { message = "Product not found" }) { StatusCode = 404 };
            }
            return new JsonResult(productData);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListProductByCategoryId(ReqByIdObj req)
        {
            var list = await iProductTrObService.GetListProductByCategoryId(req);

            if (list == null || list.Count == 0)
            {
                return new JsonResult(new { message = "No products for this category" }) { StatusCode = 404 };
            }

            return new JsonResult(list);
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
    }
}
