using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [Route("v{X-Version:apiVersion}/Wishlist")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistTrService wishlistService;

        public WishlistController(IWishlistTrService wishlistService)
        {
            this.wishlistService = wishlistService;
        }

        [HttpPost("add-with-wishlist")]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndWishlist(ReqAddCustAndWishlistObj request)
        {
            await wishlistService.AddCustAndWishlist(request);
            return new JsonResult(new ResponseSuccesObj());
        }

        [HttpDelete("{custId}")]
        [MapToApiVersion("1")]
        public async Task<JsonResult> DeleteCustAndWishlist(long custId)
        {
            //await iCustTrService.DeleteCustAndWishlist(custId);
            return new JsonResult(new ResponseSuccesObj());
        }
    }


}
