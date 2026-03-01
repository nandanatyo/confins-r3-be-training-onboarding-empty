using AdIns.Template.DTO.Request.CustAddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustAddrTrService
    {
        Task AddCustAddr(ReqAddCustAddrObj request);
    }
}
