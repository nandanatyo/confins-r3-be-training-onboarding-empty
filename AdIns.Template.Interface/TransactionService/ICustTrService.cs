using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
        Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request);
        Task<Cust> EditCustAndCustAddr(ReqEditCustAndListCustAddrObj request);
        Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);
    }
}
