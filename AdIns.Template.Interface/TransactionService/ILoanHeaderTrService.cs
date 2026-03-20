using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;

namespace AdIns.Template.BusinessService.TransactionService
{
    public interface ILoanHeaderTrService
    {
        Task<LoanHeader> AddEditRangeLoanHeaderLoanDetail(ReqAddEditRangeLoanHeaderLoanDetailObj req);
        Task<bool> DeleteLoanHeaderLoanDetail(ReqByNoObj req);
    }
}
