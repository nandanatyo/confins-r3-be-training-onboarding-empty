using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.RefAddress;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddressTrObService
    {
        Task<ResRefAddressObj> GetRefAddressById(ReqByIdObj request);
        Task<RefAddr> GetRefAddrByName(ReqByNameObj request);
        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();
    }
}
