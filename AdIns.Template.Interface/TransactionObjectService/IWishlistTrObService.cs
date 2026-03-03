using AdIns.Template.DTO.Request.Wishlist;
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
        Task<ResWishlistListObj> GetWishlistByCustId(long custId);
        Task<bool> IsProductInWishlist(long custId, long productId);
    }
}
