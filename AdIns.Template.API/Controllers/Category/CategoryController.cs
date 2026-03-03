using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers.Category
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObjService iCategoryTrObjService;
        private readonly ICategoryTrService iCategoryTrService;

        public CategoryController (ICategoryTrObjService _iCategoryTrObjService, ICategoryTrService _iCateogryTrService)
        {
            this.iCategoryTrObjService = _iCategoryTrObjService;
            this.iCategoryTrService = _iCateogryTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCategory(ReqAddCategoryObj request)
        {
            await iCategoryTrService.AddCategory(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

