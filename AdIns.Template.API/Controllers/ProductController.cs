using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.product;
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
    public class ProductController : Controller
    {
        private readonly IProductTrService iProductTrService;
        private readonly IProductTrObService iProductTrObService;

        public ProductController(IProductTrService iProductTrService, IProductTrObService iProductTrObService)
        {
            this.iProductTrService = iProductTrService;
            this.iProductTrObService = iProductTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditProduct(ReqAddEditProductObj req)
        {
            await iProductTrService.AddEditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProductsPost()
        {
            ResListProductByCategoryID response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            var response = await iProductTrObService.GetProductByProductCode(req);
            return new JsonResult(response);
        }
    }
}
