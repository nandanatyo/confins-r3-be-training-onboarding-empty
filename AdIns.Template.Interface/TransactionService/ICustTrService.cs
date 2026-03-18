using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
        Task<Cust> AddEditCustAndCustAddr(ReqAddEditCustAndListCustAddrObj req);
        Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);
    }
}
