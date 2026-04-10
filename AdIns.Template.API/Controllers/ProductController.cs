using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Journal.DataModel.GenericTransactionModel;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ReqByCodeObj = AdIns.Template.DTO.Request.General.ReqByCodeObj;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/Product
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

        [Route("GetProductByProductId")] // URL: /v1/Product/GetProductByProductId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductId(ReqByIdObj req)
        {
            
            try
            {
                Product prod = iProductTrObService.GetProductByProductId(req).Result;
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
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }
        }

        [Route("GetProductByProductCode")] // URL: /v1/Product/GetProductByProductCode
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            
            try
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
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }
        }

        [Route("GetProductListByCategoryId")] // URL: /v1/Product/GetProductListByCategoryId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductListByCategoryId(ReqByIdObj req)
        {
            ResListProductObj res = iProductTrObService.GetProductListByCategoryId(req).Result;

            return new JsonResult(res);
        }

        [Route("GetAllProductList")] // URL: /v1/Product/GetAllProductList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProductList()
        {
            ResListProductObj res = iProductTrObService.GetAllProductList().Result;

            return new JsonResult(res);
        }

        [Route("AddEditProduct")] // URL: /v1/Product/AddEditProduct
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
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }
            
        }

        [Route("DeleteProduct")] // URL: /v1/Product/DeleteProduct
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
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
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
