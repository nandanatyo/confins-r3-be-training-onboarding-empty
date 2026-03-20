using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Loan;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanHeaderTrObService
    {
        Task<ResLoanHeaderObj> GetLoanHeaderObjByLoanNo(ReqByStringObj req);
        Task<LoanHeader> GetLoanHeaderEntByLoanNo(ReqByStringObj req);
        Task<ResLoanHeaderWithBooksObj> GetLoanDataByLoanNo(ReqByStringObj req);
        Task<List<LoanDetail>> GetListLoanDetailByLoanHeaderId(ReqByIdObj req);
    }
}
