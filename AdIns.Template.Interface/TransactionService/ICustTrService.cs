using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Wishlist;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
            Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndListCustAddrObj request);

            Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);

    }
}
