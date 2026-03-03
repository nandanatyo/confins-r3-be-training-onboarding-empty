using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IWishlistTrService
    {
        Task<ResAddEditWishlistObj> AddWishlist(ReqAddEditWishlistObj request);
        Task<bool> DeleteWishlist(long wishlistId);
        Task<int> AddWishlistRange(ReqWishlistRangeObj request);
        Task<int> DeleteWishlistRange(ReqWishlistRangeObj request);
        Task<ResWishlistListObj> GetWishlistByCustId(long custId);
    }
}
