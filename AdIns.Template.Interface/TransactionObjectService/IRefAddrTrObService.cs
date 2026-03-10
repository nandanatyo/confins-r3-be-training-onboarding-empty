using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Refaddr;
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

        Task<ResRefAddrListObj> GetAllRefAddrs();

        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();
    }
}
