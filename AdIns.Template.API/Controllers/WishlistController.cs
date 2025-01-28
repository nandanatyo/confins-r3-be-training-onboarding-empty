using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        public readonly IWishlistTrService iWishlistTrService;

        public WishlistController(IWishlistTrService iWishlistTrService)
        {
            this.iWishlistTrService = iWishlistTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddWishlistRange(ReqAddListWishlistObj req)
        {
            await iWishlistTrService.AddWishlistRange(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteWishlistRangeByListWishlistId(ReqDeleteWishlistByListWishlistId req)
        {
            await iWishlistTrService.DeleteWishlistRangeByListWishlistId(req);

            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
