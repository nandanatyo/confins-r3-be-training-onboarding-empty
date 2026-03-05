using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.API.Controllers;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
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

        public ProductController(
            IProductTrService iProductTrService,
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

        public async Task<JsonResult> AddEditProduct(ReqAddProductObj req)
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
            ResListProductByCategoryID response = await iProductTrObService.GetAllProducts();

            return new JsonResult(response);
        }
    }
}


//private readonly IProductTrService productService;

//public ProductController(IProductTrService productService)
//{
//    this.productService = productService;
//}

//[Route("[action]")]
//[HttpPost]
//[AllowAnonymous]
//public async Task<JsonResult> AddProduct(ReqAddProductObj req)
//{
//    try
//    {
//        await productService.AddProduct(req);
//        return new JsonResult(new ResponseSucessObj());
//    }
//    catch (Exception ex)
//    {
//        return new JsonResult(new
//        {
//            StatusCode = 500,
//            Message = "An error occurred while saving the product.",
//            Error = ex.Message,
//            InnerError = ex.InnerException?.Message
//        });
//    }
//}

//[Route("[action]")]
//[HttpPost]
//[AllowAnonymous]
//public async Task<JsonResult> EditProduct(ReqEditProductObj req)
//{
//    try
//    {
//        await productService.EditProduct(req);
//        return new JsonResult(new ResponseSucessObj());
//    }
//    catch (Exception ex)
//    {
//        return new JsonResult(new
//        {
//            StatusCode = 500,
//            Message = "An error occurred while updating the product.",
//            Error = ex.Message,
//            InnerError = ex.InnerException?.Message
//        });
//    }
//}

//[Route("[action]")]
//[HttpPost]
//[AllowAnonymous]
//public async Task<JsonResult> DeleteProduct(ReqDeleteProductObj req)
//{
//    try
//    {
//        await productService.DeleteProduct(req);
//        return new JsonResult(new ResponseSucessObj());
//    }
//    catch (Exception ex)
//    {
//        return new JsonResult(new
//        {
//            StatusCode = 500,
//            Message = "An error occurred while deleting the product.",
//            Error = ex.Message,
//            InnerError = ex.InnerException?.Message
//        });
//    }
//}
//    }