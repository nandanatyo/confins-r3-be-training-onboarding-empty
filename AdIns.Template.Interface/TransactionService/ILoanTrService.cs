using AdIns.Core.Service;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.loanheader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task<LoanHeader> AddEditLoan(ReqAddEditLoanHeaderObj req);
        Task DeleteLoan(ReqDeleteLoanObj req);
    }
}
