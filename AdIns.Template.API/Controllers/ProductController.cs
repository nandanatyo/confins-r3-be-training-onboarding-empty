using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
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
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObjService _iProductTrObjService;
        private readonly IProductTrService _iProductTrService;

        public ProductController(IProductTrObjService IProductTrObjService, IProductTrService IProductTrService)
        {
            this._iProductTrObjService = IProductTrObjService;
            this._iProductTrService = IProductTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddProduct(ReqAddProductObj req)
        {
            await _iProductTrService.AddProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ShowProducts()
        {
            return new JsonResult(_iProductTrObjService.GetAllProduct());
        }
    }
}
