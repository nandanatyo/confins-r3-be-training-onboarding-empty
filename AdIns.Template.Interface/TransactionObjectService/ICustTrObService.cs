using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICustTrObService
    {
        Task<ResCustByCustIdObj> GetCustByCustId(ReqByCustId req);
        Task<Cust> GetCustByCustName(ReqByNameObj req);
        Task<ResCustListObj> GetAllCust();

        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);

        Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req);
    }
}
