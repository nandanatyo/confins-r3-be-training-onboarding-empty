using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICustTrobService
    {
        Task<Cust> GetCustByFullName(ReqByNameObj req);
        Task<Cust> GetCustByIdNo(ReqByCodeObj req);
        Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData();

        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);

    }
}
