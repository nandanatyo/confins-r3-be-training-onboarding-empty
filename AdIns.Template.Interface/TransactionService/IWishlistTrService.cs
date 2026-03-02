using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IWishlistTrService
    {
        Task<List<Wishlist>> AddWishlist(ReqAddWishlistObj req);
        Task DeleteWishlist(ReqByIdListObj req);
    }
}
