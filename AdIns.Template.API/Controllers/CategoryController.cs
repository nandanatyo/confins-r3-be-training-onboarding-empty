using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MimeKit.Cryptography;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObjService _iCategoryTrObjService;
        private readonly ICategoryTrService _iCategoryTrService;

        public CategoryController(ICategoryTrObjService iCategoryTrObjService, ICategoryTrService iCategoryTrService)
        {
            this._iCategoryTrObjService = iCategoryTrObjService;
            this._iCategoryTrService = iCategoryTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCategory(ReqAddCategoryObj req)
        {
            await _iCategoryTrService.AddCategory(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
