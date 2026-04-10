using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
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

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/Product
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly ICategoryTrService iCategoryTrService;

        public CategoryController (ICategoryTrObService iCategoryTrObService,
            ICategoryTrService iCategoryTrService)
        {
            this.iCategoryTrObService = iCategoryTrObService;
            this.iCategoryTrService = iCategoryTrService;
        }


        [Route("GetCategoryByCategoryId")] // URL: /v1/Product/GetCategoryByCategoryId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCategoryByCategoryId(ReqByIdObj req)
        {
            
            try
            {
                Category category = iCategoryTrObService.GetCategoryByCategoryId(req).Result;
                ResCategoryObj res = new ResCategoryObj()
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    IsParent = category.IsParent,
                    ParentId = category.ParentId,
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

        [Route("GetCategoryByCategoryName")] // URL: /v1/Product/GetCategoryByCategoryName
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCategoryByCategoryName(ReqByNameObj req)
        {
            
            try
            {
                Category category = iCategoryTrObService.GetCategoryByCategoryName(req).Result;
                ResCategoryObj res = new ResCategoryObj()
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    IsParent = category.IsParent,
                    ParentId = category.ParentId,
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

        [Route("GetCategoryListByParentId")] // URL: /v1/Product/GetCategoryListByParentId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCategoryListByParentId(ReqByIdObj req)
        {
            ResListCategoryObj res = iCategoryTrObService.GetCategoryListByParentId(req).Result;

            return new JsonResult(res);
        }


        [Route("GetAllCategoryList")] // URL: /v1/Product/GetAllCategoryList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCategoryList()
        {
            ResListCategoryObj res = iCategoryTrObService.GetAllCategoryList().Result;

            return new JsonResult(res);
        }

        [Route("AddEditCategory")] // URL: /v1/Product/AddEditCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCategory(ReqAddEditCategoryObj req)
        {
            try
            {
                await iCategoryTrService.AddEditCategory(req);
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

        [Route("DeleteCategory")] // URL: /v1/Product/DeleteCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteCategory(ReqByIdObj req)
        {
            try
            {
                await iCategoryTrService.DeleteCategory(req);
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
