using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;

namespace AdIns.Template.API.Controllers
{
    //HARUS ADA 3 LINE DIBAWAH INI DI TIAP CONTROLLER
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CategoryController : Controller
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

        public async Task<JsonResult> AddCategory(ReqAddCategoryObj req)
        {
            await iCategoryTrService.AddCategory(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetCategoryById(ReqByIdObj req)
        {
            var res = await iCategoryTrObService.GetCategoryById(req);

            return new JsonResult(res);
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
