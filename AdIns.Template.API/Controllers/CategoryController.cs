using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObServices;
        private readonly ICategoryTrService iCategoryTrServices;

        public CategoryController(ICategoryTrObService iCategoryTrObService, ICategoryTrService iCategoryTrService)
        {
            this.iCategoryTrObServices = iCategoryTrObService;
            this.iCategoryTrServices = iCategoryTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCategory(ReqAddCategoryObj req)
        {
            await iCategoryTrServices.AddCategory(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
