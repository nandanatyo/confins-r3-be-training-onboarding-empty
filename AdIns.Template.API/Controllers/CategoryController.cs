using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly ICategoryTrService iCategoryTrService;

        public CategoryController(ICategoryTrObService categoryTrObService,
            ICategoryTrService iCategoryTrService)
        {
            this.iCategoryTrObService = categoryTrObService;
            this.iCategoryTrService = iCategoryTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersionAttribute("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCategory(ReqAddCategoryObj req)
        {
            await iCategoryTrService.AddCategory(req);
            return new JsonResult(new ResponseSucessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersionAttribute("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCategoryByCategoryId(ReqByIdObj req)
        {
            Category response = await iCategoryTrObService.GetCategoryById(req);

            return new JsonResult(response);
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
