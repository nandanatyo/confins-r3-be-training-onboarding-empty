using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task<ResLoanObj> AddLoan(ReqAddLoanObj req);
        Task<ResLoanObj> ReturnLoan(ReqReturnLoanObj req);
        Task DeleteLoan(ReqGetByIdObj req);
         Task<ResLoanByLoanNoObj> EditLoan(ReqEditLoanObj req);
    }
}