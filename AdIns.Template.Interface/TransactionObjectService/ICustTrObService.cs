using AdIns.DataModel.Approval;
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
        Task<ResListCustAndCustAddrObj> GetCustAndCustAddr();
        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);


    }
}
