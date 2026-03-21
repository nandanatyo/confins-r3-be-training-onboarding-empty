using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Request.General;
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
        Task AddEditRange(ReqAddEditLoanObj req);
        Task DeleteRange(ReqByNoObj req);
        Task ReturnLoan(ReqReturnLoanObj req);
    }
}
