using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Category;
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

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersionAttribute("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult>AddProduct(ReqAddCategoryObj req)
        //{
        //    await iCategoryTrService.AddProduct(req);
        //    return new JsonResult(new ResponseSucessObj());
        //}

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersionAttribute("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult>EditProduct(ReqAddCategoryObj req)
        //{
        //    await iCategoryTrService.EditProduct(req);
        //    return new JsonResult(new ResponseSucessObj());
        //}

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersionAttribute("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> DeleteProduct(ReqAddCategoryObj req)
        //{
        //    await iCategoryTrService.DeleteProduct(req);
        //    return new JsonResult(new ResponseSucessObj());
        //}

    }
}
