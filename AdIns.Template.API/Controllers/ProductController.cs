using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.generic;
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

        public ProductController(IProductTrObService iProductTrObService,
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

        public async Task<JsonResult> AddProduct(ReqAddEditProductObj req)
        {
            await iProductTrService.AddEditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProducts()
        {
            ResListProduct response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = iProductTrObService.GetProductByProductCode(req).Result;

            ResProductObj res = new ResProductObj()
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                price = product.Price,
                stock = product.Stock,
                CategoryId = product.CategoryId,
                CategoryName = product.ProductName
            };

            return new JsonResult(res);
        }
    }
}