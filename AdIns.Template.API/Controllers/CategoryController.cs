using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly ICategoryTrService iCategoryTrService;

        public CategoryController(ICategoryTrObService iCategoryTrObService,
            ICategoryTrService iCategoryTrService)
        {
            this.iCategoryTrObService = iCategoryTrObService;
            this.iCategoryTrService = iCategoryTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddCategory(ReqAddCategoryObj Req)
        {
            await iCategoryTrService.AddCategory(Req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetCategoryByCategoryId(ReqByIdObj Req)
        {
            await iCategoryTrObService.GetCategoryById(Req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCategories()
        {
            ResCategoryListObj response = iCategoryTrObService.GetAllCategories().Result;

            return new JsonResult(response);
        }
    }
}
