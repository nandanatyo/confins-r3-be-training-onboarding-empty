using AdIns.Template.DTO.Request.RefAddr;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IRefAddrTrService
    {
        Task AddRefAddr(ReqAddRefAddrObj request);
    }
}