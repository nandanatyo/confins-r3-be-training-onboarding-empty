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
using AdIns.Template.DTO.Request.Customer;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Request.Wishlist;

namespace AdIns.Template.API.Controllers.Shipping
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistTrService iWishlistTrService;

        public WishlistController(IWishlistTrService _iWishlistTrService)
        {
            this.iWishlistTrService = _iWishlistTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddListWishlist(ReqAddListWishlistObj request)
        {
            await iWishlistTrService.AddListWishlist(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteListWishlist(ReqDeleteListWishlistObj request)
        {
            await iWishlistTrService.DeleteListWishlist(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

