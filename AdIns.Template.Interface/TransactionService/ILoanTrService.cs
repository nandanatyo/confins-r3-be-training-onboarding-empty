using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task<ResponseSuccessObj> AddEditLoan(ReqAddEditLoanObj req);
        Task<ResponseSuccessObj> DeleteLoan(ReqByIdObj req);
        Task<ResponseSuccessObj> AddEditLoanRange(ReqAddEditLoanRangeObj req);
    }
}
