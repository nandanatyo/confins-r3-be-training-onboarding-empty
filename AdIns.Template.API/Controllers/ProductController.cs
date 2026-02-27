using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Product;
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
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObService iProductTrObServices;
        private readonly IProductTrService iProductTrServices;

        public ProductController(IProductTrObService iProductTrObService, IProductTrService iProductTrService)
        {
            this.iProductTrObServices = iProductTrObService;
            this.iProductTrServices = iProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddProduct(ReqAddProductObj req)
        {
            await iProductTrServices.AddProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
