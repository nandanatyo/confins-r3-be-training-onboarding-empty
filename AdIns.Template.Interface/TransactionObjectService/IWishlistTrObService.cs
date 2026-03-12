using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IWishlistTrObService
    {
        Task<List<ResWishlistObj>> GetWishlistByWishlistId(ReqByIdObj request);
        Task<List<Wishlist>> GetWishlistByCustIdNoTracking(ReqByIdObj request);
        Task<List<ResWishlistObj>> GetWishlistByCustId(ReqByIdObj request);
    }
}
