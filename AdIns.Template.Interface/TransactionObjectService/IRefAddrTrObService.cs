using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.ref_addr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddrTrObService
    {
        Task<ResRefAddrObj> GetRefAddrById(ReqByIdObj req);
        Task<Ref_Addr> GetRefAddrByName(ReqByNameObj req);
        Task<ResRefAddrListObj> GetAllRefAddr();
        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();
    }
}
