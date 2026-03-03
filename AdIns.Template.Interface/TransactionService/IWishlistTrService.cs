using AdIns.Template.DataModel.Entities;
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

        Task<Cust> AddCustAndWishlist(ReqAddCustAndWishlistObj req);

        Task DeleteCustAndWishlist(long custId);
    }
}
