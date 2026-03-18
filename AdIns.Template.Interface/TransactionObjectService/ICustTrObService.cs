using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICustTrObService
    {
        Task<Cust> GetCustByFullName(ReqByNameObj req);
        Task<Cust> GetCustByIdNo(ReqByCodeObj req);
        Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData();
        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);
        Task<Cust> GetCustByCustId(ReqByIdObj req);
        Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req);
    }
}
