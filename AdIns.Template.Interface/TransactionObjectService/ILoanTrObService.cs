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
        Task<ResLoanObj> GetLoanById(ReqByIdObj req);
        Task<ResListLoanObj> GetAllLoan();
    }
}
