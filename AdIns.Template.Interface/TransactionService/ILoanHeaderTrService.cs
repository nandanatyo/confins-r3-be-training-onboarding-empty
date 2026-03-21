using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanHeaderTrService
    {
        Task<LoanHeader> AddEditRangeLoanHeaderLoanDetail(ReqAddEditRangeLoanHeaderLoanDetailObj req);
        Task<bool> DeleteLoanHeaderLoanDetail(ReqByNoObj req);
    }
}
