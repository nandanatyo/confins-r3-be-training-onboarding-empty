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
    public interface ILoanHeaderTrObService
    {
        Task<LoanHeader> GetLoanHeaderByLoanNo(ReqByNoObj req);
        Task<ResListLoanHeaderObj> GetAllLoanHeader();
    }
}
