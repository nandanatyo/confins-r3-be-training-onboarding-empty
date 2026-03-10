using AdIns.Template.DataModel.Entities;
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
        Task<Cust> GetCustByFullName(ReqByNameObj req); 
        Task<Cust> GetCustByIdNo(ReqByCodeObj req);

        Task<ResCustDetailObj> GetCustomerDetailById(ReqByIdObj req);

        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);

        Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData();

        Task<Cust> GetCustByCustId(ReqByIdObj req);
    }
}
