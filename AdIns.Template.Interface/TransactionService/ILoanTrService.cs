using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task<ResLoanObj> AddLoan(ReqAddLoanObj request);
        Task<ResLoanObj> ReturnLoan(ReqEditLoanObj request);
        Task DeleteLoan(ReqByLoanNo request);
    }
}
