using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.LoanHeader;
using AdIns.Template.DTO.Res.LoanHeader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService 
    {
        Task AddLoan(ReqAddLoanHeader req);
        Task EditLoan(ReqEditLoanHeader req);
        Task DeleteLoanRange(ReqDeleteLoanHeaderRange req);
        Task ReturnLoan(ReqReturnLoanHeader req);

    }
}
