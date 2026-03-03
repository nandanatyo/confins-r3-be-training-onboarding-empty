using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.CustomObj;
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
        Task<ResListRefAddrObj> GetRefAddress();
        Task<RefAddrObj> GetRefAddressByCode(ReqByCodeObj req);
    }
}
