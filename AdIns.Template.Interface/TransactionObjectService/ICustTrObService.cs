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
        Task<Cust> GetCustByCustId(ReqByIdObj req);
        Task<CustAddr> GetCustAddrByCustId(ReqByIdObj req);
        Task<Cust> GetCustByCustIdForUpdate(ReqByIdObj req);
        Task<Cust> GetCustGenderByCustId(ReqByIdObj req);
        Task<Cust> GetCustByCustIdNo(ReqByIdNoObj req);
        Task<ResListCustObj> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req);
        Task<Cust> GetCustByCustFullName(ReqByNameObj req);
        Task<ResListCustAndCustAddrObj> GetCustAndCustAddrData();
        Task<ResCustAndCustAddrObj> GetAllCustDataByCustId(ReqByIdObj req);
        Task<ResCustAndCustAddrObj> GetAllCustAddrByCustId(ReqByIdObj req);
        Task<ResCheckIdNoObj> CheckCustIdNo(ReqByIdObj req);
        Task<ReqGetCustAndWishlistDataByCustName> GetCustAndWishlistDataByCustName(ReqByNameObj req);
    }
}
