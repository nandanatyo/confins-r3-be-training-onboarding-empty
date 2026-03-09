using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/Product
    [ApiController]

    public class ProductController : ControllerBase
    {
        private readonly IProductTrObService iProductTrObService;
        private readonly IProductTrServices iProductTrService;

        public ProductController(IProductTrObService iProductTrObService,IProductTrServices iProductTrService)
        {
            this.iProductTrObService = iProductTrObService;
            this.iProductTrService = iProductTrService;
        }

        [Route("[action]")] // URL: /v1/Product/GetProductByProductId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductId(ReqByIdObj req)
        {
            Product prod = iProductTrObService.GetProductByProductId(req).Result;
            ResProductObj res = new ResProductObj()
            {
                ProductId= prod.ProductId,
                ProductCode = prod.ProductCode,
                ProductName = prod.ProductName,
                Price = prod.Price,
                Stock = prod.Stock,
                CategoryId = prod.CategoryId,
            };
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/Product/GetProductByProductCode
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            Product prod = iProductTrObService.GetProductByProductCode(req).Result;
            ResProductObj res = new ResProductObj()
            {
                ProductId = prod.ProductId,
                ProductCode = prod.ProductCode,
                ProductName = prod.ProductName,
                Price = prod.Price,
                Stock = prod.Stock,
                CategoryId = prod.CategoryId,
            };
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/Product/GetProductListByCategoryId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductListByCategoryId(ReqByIdObj req)
        {
            ResListProductObj res = iProductTrObService.GetProductListByCategoryId(req).Result;
            return new JsonResult(res);

        }

        [Route("[action]")] // URL: /v1/Product/GetAllProductList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProductList()
        {
            ResListProductObj res = iProductTrObService.GetAllProductList().Result;
            return new JsonResult(res);
        }
        //API CREATE
        [Route("[action]")] // URL: /v1/Product/AddEditProductList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditProduct(ReqAddEditProductObj req)
        {
            try
            {
                await iProductTrService.AddEditProduct(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch (System.Exception ex)
            {
                //check jika Innerexception adalah AdInsCustomException
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.CustomMessage,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)   
                    };
                }
                throw ex;
            }
        }
        [Route("[action]")] // URL: /v1/Product/AddEditProductList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProduct(ReqByCodeObj req)
        {
            try
            {
                await iProductTrService.DeleteProduct(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch(System.Exception ex)
            {
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.CustomMessage,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }  
        }
    }
}

