using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/Category
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly ICategoryTrService iCategoryTrService;

        public CategoryController(ICategoryTrObService iCategoryTrObService, ICategoryTrService iCategoryTrService)
        {
            this.iCategoryTrObService = iCategoryTrObService;
            this.iCategoryTrService = iCategoryTrService;
        }

        [Route("[action]")] // URL: /v1/Category/GetCategoryByCategoryId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetCategoryByCategoryId(ReqByIdObj req)
        {
            Category category = iCategoryTrObService.GetCategoryByCategoryId(req).Result;
            ResCategoryObj res = new ResCategoryObj()
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                IsParent = category.IsParent,
                ParentId = category.Parent_Id,
            };
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/Product/AddEditProductList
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

        [Route("[action]")] // URL: /v1/Category/DeleteCategory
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
            catch(System.Exception ex)
            {
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode,
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
        }
    }
}
