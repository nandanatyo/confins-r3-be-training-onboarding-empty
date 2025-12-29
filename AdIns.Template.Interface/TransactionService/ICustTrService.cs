using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Rule.Request.Cust;
using AdIns.Template.DTO.Rule.Response.Cust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICustTrService
    {
        Task<Cust> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request);
        Task EditCustAndCustAddr(ReqAddCustAndListCustAddrObj request);
        Task<ResCustGenderRuleObj> CheckCustomerGenderRule(ReqByIdObj req);
        Task<ResListCustFamilyRuleObj> CheckCustomerFamilyRule(ReqByIdObj req);
        Task<ResCheckSellingRateObj> CheckSellingRate(ReqByIdObj req);
        Task<ResCheckIdNoObj> CheckNegativeCustomer(ReqByIdObj req);
        Task<ResCustDiscountObj> EvaluateCustomerDiscount(ReqByIdObj req);
        Task AddCustDiscount(ReqCustDiscObj req);
        Task AddEditCust(ReqAddEditCustObj request);
        Task AddCustAndWishlist(ReqAddCustAndWishlistObj request);
        Task AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request);
        Task AddCustAndWishlistFromIntegration(ReqAddCustAndWishlistObj request);

        Task<ResCheckSellingRateObj> CheckSellingRateByJob(RequestCheckSellingRateByJobObj req);

    }
}
