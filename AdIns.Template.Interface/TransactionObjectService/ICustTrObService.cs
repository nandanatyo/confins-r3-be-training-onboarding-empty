using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustAddr;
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
        Task<ResCustAndCustAddrObj> GetCustDataByCustId(ReqByIdObj req);
        Task<Cust> GetCustByIdNo(ReqByCodeObj req);
        Task<ResListCustAndCustAddrObj> GetCustAndCustAddrObj();
        Task<Cust> GetCustByCustId(ReqByIdObj req);
        Task<List<CustAddr>> GetCustAddrsByCustId(ReqByIdObj req);
    }
}
