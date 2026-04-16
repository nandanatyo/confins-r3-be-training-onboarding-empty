using AdIns.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;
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
        Task<RefAddr> GetRefAddrByRefAddrId(ReqByIdObj req);
        Task<RefAddr> GetRefAddrByRefAddrCode(ReqByCodeObj req);
        Task<ResListRefAddrObj> GetAllRefAddrList();
        Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue();
    }
}
