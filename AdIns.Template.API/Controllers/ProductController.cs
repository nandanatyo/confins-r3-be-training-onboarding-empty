using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.generic;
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

    public class ProductController : ControllerBase
    {
        private readonly IProductTrService iProductTrService;

        public ProductController(IProductTrService iProductTrService, IProductTrObService iProductTrObService)
        {
            this.iProductTrService = iProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]


        public async Task<JsonResult> AddProduct(ReqAddEditProductObj req)
        {
            await iProductTrService.AddEditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
