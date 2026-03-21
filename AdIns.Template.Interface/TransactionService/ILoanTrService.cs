using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.LoanHeader;
using AdIns.Template.DTO.Request.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService
    {
        Task<LoanHeader> AddLoanHeaderAndDetail(ReqAddLoanDetailAndLoanHeaderObj req);
        Task ReturnLoan(ReqByIdObj req);
        Task DeleteLoan(ReqByIdObj req);
    }
}