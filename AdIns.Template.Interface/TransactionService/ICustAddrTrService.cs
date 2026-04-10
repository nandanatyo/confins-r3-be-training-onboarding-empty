using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustAddrTrService
    {
        Task<Cust> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req);
        Task DeleteCustAndCustAddr(ReqByCodeObj req);
    }
}
