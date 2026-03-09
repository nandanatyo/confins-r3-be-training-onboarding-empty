using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustAddrTrService
    {
        Task DeleteCustAddr(ReqByIdObj req);
    }
}
