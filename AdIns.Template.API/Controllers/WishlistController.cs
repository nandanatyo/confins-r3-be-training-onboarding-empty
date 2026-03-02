using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistTrObService iWishlistTrObService;
        private readonly IWishlistTrService iWishlistTrService;

        public WishlistController(IWishlistTrObService iWishlistTrObService, IWishlistTrService iWishlistTrService)
        {
            this.iWishlistTrObService = iWishlistTrObService;
            this.iWishlistTrService = iWishlistTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListWishlistByCustId(ReqByIdObj request)
        {
            ResWishlistListObj res = await iWishlistTrObService.GetListWishlistByCustId(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddWishlist(ReqAddWishlistObj request)
        {
            List<Wishlist> res = await iWishlistTrService.AddWishlist(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteWishlist(ReqByIdListObj request)
        {
            await iWishlistTrService.DeleteWishlist(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
