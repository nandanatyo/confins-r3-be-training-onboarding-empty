using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RefAddr;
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
        Task<RefAddr> GetRefAddrByName(ReqByNameObj req);
        Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req);
        Task<ResRefAddrListObj> GetAllRefAddrs();

        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();


    }
}
