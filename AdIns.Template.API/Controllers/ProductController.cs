using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.product;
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

        public ProductController(IProductTrService iProductTrService, 
            IProductTrObService iProductTrObService)
        {
            this.iProductTrService = iProductTrService;
            this.iProductTrObService = iProductTrObService;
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
        public async Task<JsonResult> GetAllProductsPost()
        {
            ResListProductByCategoryID response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            var res = await iProductTrObService.GetProductByProductCode(req.Code);
            return new JsonResult(res);
        }


        [Route("edit")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditProduct(ReqAddEditProductObj req)
        {
            await iProductTrService.AddEditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("delete")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProduct(ReqDeleteProductObj req)
        {
            await iProductTrService.DeleteProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("getById")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductId(ReqByIdObj req)
        {
            var res = await iProductTrObService.GetProductByProductId(req.Id);
            return new JsonResult(res);
        }


    }
}
