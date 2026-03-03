using AdIns.Template.DataModel.Entities;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddrTrObService
    {
        Task<RefAddr> GetByCode(string code);
    }
}