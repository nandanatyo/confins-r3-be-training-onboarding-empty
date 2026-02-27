using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.refaddr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
        Task AddRefAddr(ReqAddRefAddrObj request);
    }
}
