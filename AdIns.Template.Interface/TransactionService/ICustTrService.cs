using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.customer;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
        Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req);
        Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);
    }
}
