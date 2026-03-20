using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.book;
using AdIns.Template.DTO.Response.loan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
    {
        Task<LoanHeader> GetLoanHeaderByLoanHeaderId(ReqByIdObj req);
        Task<ResLoanHeaderObj> GetLoanDataByLoanHeaderId(ReqByIdObj req);
    }
}
