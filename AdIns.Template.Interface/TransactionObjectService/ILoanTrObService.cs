using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
    {
        Task<ResLoanObj> GetByLoanNo(ReqByNoObj req);
        Task<LoanHeader> GetByLoanNoEntity(string loanNo);
        Task<ResLoanListObj> GetAll();

        Task<string> GenerateLoanNo();
    }
}
