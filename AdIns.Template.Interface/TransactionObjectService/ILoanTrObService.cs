using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.LoanDetail;
using AdIns.Template.DTO.Res.LoanHeader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
    {
        Task<ResListLoanHeader> GetAllLoan();
        Task<ResLoanHeader> GetLoanById(ReqByIdObj req);
        Task<ResLoanHeader> GetLoanByNo(ReqByCodeObj req);

        Task<LoanHeader> GetLoanByIdEntity(ReqByIdObj req);
        Task<LoanHeader> GetLoanWithDetails(ReqByIdObj req);
        Task<ResListLoanBookInfo> GetBooksByIds(List<long> bookIds);
    }
}
