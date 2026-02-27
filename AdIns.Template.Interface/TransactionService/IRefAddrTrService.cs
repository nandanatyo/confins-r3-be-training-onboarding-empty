using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.refaddr;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
        Task AddRefAddr(ReqAddRefAddrObj request);
    }
}
