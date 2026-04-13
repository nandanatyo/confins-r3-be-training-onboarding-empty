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
    public interface ICustAddrTrObService
    {
        Task<Cust> GetCustByCustId(ReqByIdObj req);
        Task<Cust> GetCustByIdNo(ReqByCodeObj req);
        Task<ResListCustObj> GetAllCustList();
        Task<ResListCustAddrObj> GetAllCustAddrListByCustId(ReqByIdObj req);
    }
}
