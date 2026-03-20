using AdIns.Template.DTO.Request.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task AddEditLoan(ReqAddEditLoanHeaderObj request);
        Task DeleteLoan(ReqDeleteLoanHeaderObj loanHeaderIds);
    }
}
