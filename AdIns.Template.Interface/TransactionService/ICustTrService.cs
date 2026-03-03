using AdIns.Foundation.DTO.Request.CUSTOMER.CustAddr;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
        Task<Cust> AddCustAndTaskAddr(ReqAddCustAndListCustAddrObj req);

        Task<ResCustDetailObj> GetCustomerById(ReqByIdObj req);
    }
}
