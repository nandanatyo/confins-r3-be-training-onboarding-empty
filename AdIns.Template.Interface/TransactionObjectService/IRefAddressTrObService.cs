using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.refaddress;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IRefAddressTrObService
    {
        Task<ResRefAddressObj> GetRefAddressById(ReqByIdObj req);
        Task<RefAddr> GetRefAddrByCode(ReqByCodeObj req);
        Task<RefAddr> GetRefAddrByName(ReqByNameObj req);
        Task<ResRefAddressListObj> GetAllCategories();
    }
}