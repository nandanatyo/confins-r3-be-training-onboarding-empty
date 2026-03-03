using System;
using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Category;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Request.Product;

namespace AdIns.Template.API.Controllers.Product
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObjService iProductTrObjService;
        private readonly IProductTrService iProductTrService;

        public ProductController(IProductTrObjService _iProductTrObjService, IProductTrService _iProductTrService)
        {
            this.iProductTrObjService = _iProductTrObjService;
            this.iProductTrService = _iProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddProduct(ReqAddCustAndCustAddr request)
        {
            await iProductTrService.AddProduct(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditProduct(ReqEditProductObj request)
        {
            await iProductTrService.EditProduct(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProduct(ReqDeleteProductObj request)
        {
            await iProductTrService.DeleteProduct(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

