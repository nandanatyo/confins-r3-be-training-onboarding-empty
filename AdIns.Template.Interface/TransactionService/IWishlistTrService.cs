using AdIns.Template.DTO.Request.general;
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
        Task<ResWishlistObj> AddRangeWishlist(ReqWishlistRangeObj request);
        Task DeleteWishlist(ReqByIdObj request);
    }
}
