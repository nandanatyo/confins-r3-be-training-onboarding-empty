using AdIns.Template.DTO.Request.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IWishlistTrService
    {
        Task AddWishlistRange(ReqAddListWishlistObj req);
        Task DeleteWishlistRangeByListWishlistId(ReqDeleteWishlistByListWishlistIdObj req);
    }
}
