using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Loan;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public interface ILoanHeaderTrObService
    {
        Task<LoanHeader> GetLoanHeaderByLoanNo(ReqByNoObj req);
        Task<ResListLoanHeaderObj> GetAllLoanHeader();
    }
}
