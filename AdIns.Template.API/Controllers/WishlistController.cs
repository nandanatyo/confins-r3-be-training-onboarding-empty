using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistTrService iWishlistTrService;

        public WishlistController(IWishlistTrService iWishlistTrService)
        {
            this.iWishlistTrService = iWishlistTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> AddWishlist([FromBody] ReqAddEditWishlistObj request)
        {
            try
            {
                ResAddEditWishlistObj response = await iWishlistTrService.AddWishlist(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteWishlist(long wishlistId)
        {
            try
            {
                bool result = await iWishlistTrService.DeleteWishlist(wishlistId);
                return Ok(new { success = result, message = "Wishlist item deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> AddWishlistRange([FromBody] ReqWishlistRangeObj request)
        {
            try
            {
                int addedCount = await iWishlistTrService.AddWishlistRange(request);
                return Ok(new { addedCount = addedCount, message = $"{addedCount} items added to wishlist" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> DeleteWishlistRange([FromBody] ReqWishlistRangeObj request)
        {
            try
            {
                int deletedCount = await iWishlistTrService.DeleteWishlistRange(request);
                return Ok(new { deletedCount = deletedCount, message = $"{deletedCount} items deleted from wishlist" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> GetWishlistByCustId(long custId)
        {
            try
            {
                ResWishlistListObj response = await iWishlistTrService.GetWishlistByCustId(custId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
