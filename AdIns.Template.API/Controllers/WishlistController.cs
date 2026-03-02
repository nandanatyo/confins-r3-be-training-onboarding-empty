using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Wishlist;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistTrObService iWishlistTrObService;
        private readonly IWishlistTrService iWishlistTrService;
        public WishlistController(IWishlistTrObService iWishlistTrObService,
            IWishlistTrService iWishlistTrService)
        {
            this.iWishlistTrObService = iWishlistTrObService;
            this.iWishlistTrService = iWishlistTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRangeWishlist(ReqWishlistRangeObj request)
        {
            ResWishlistObj res = await iWishlistTrService.AddRangeWishlist(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRangeWishlist(ReqByIdObj request)
        {
            await iWishlistTrService.DeleteWishlist(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListWishListByCustId(ReqByIdObj request)
        {
            List<ResWishlistObj> res = await iWishlistTrObService.GetWishlistByCustId(request);
            return new JsonResult(res);
        }
    }
}
