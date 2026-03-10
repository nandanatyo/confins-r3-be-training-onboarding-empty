using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddrTrObService
    {
        Task<RefAddr> GetByCode(string code);
        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();
    }
}