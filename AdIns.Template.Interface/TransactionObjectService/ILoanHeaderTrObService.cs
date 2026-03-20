using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.LoanHeader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanHeaderTrObService
    {
        Task<LoanHeader> GetLoanHeaderById(ReqByIdObj req);
        Task<LoanHeader> GetLoanHeaderByNo(ReqByCodeObj req);
        Task<ResLoanHeaderObj> GetDetailLoanHeaderByNo(ReqByCodeObj req);
    }
}
