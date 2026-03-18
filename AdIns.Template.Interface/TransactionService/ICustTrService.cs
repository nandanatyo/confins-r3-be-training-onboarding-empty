using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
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
        Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req);
        Task AddEditCustAndCustAddr(ReqAddEditCustAndListCustAddrObj req);
        Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);
    }
}
