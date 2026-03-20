using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.LoanHeader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanHeaderTrService
    {
        Task<LoanHeader> AddLoan(ReqLoanHeaderObj req);
        Task<LoanHeader> ReturnLoan(ReqReturnLoanHeaderObj req);
        Task<LoanHeader> DelLoan(ReqByCodeObj req);
    }
}
