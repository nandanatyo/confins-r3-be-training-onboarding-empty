using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
    {
        Task<LoanHeader> GetById(long id);
        Task<ResLoanByLoanNoObj> GetByLoanNo(string loanNo);
    }
}