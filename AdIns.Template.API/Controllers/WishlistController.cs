using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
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
        public readonly IWishlistTrObService iWishlistTrObService;
        public readonly IWishlistTrService iWishlistTrService;

        public WishlistController(IWishlistTrService iWishlistTrService, IWishlistTrObService iWishlistTrObService)
        {
            this.iWishlistTrService = iWishlistTrService;
            this.iWishlistTrObService = iWishlistTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListWishListByCustId(ReqByIdObj req)
        {
            Wishlist wishlist = iWishlistTrObService.GetListWishListByCustId(req).Result;

            WishListObj res = new WishListObj()
            {
                WishlistId = wishlist.WishlistId,
                CustId = wishlist.CustId,
                ProductId = wishlist.ProductId,
            };

            return new JsonResult(res);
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
        public async Task<JsonResult> DeleteWishlistRangeByListWishlistId(ReqDeleteWishlistByListWishlistIdObj req)
        {
            await iWishlistTrService.DeleteWishlistRangeByListWishlistId(req);

            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
