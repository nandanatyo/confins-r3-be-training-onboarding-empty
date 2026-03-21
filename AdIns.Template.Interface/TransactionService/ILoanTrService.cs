using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task AddLoanRange(ReqAddLoanObj req);
        Task EditLoan(ReqEditLoanObj req);
        Task DeleteLoanRange(ReqByIdObj req);
        Task ReturnLoan(ReqByIdObj req);
        Task<LoanHeader> GetLoanHeaderById(ReqByIdObj req);
    }
}
