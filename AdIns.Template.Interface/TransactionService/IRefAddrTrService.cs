using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.RefAddr;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
        Task AddRefAddr(ReqAddRefAddrObj request);
    }
}
