using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICustTrObService
    {
        Task<Cust> GetCustByCustId(ReqByIdObj req);
        Task<Cust> GetCustByFullName(ReqByNameObj req);
        //Task<ResCustAllDataObj> GetCustAllDataById(ReqGetCustAllDataObj req);
        Task<ResListCustAndCustAddrObj> GetAllCustAndCustAddr();
        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);
        Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req);
    }
}
