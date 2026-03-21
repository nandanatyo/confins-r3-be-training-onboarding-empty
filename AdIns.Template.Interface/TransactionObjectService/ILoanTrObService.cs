using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ILoanTrObService
    {
        Task<List<LoanHeader>> GetAllLoanWithDetails();
        Task<LoanHeader> GetLoanById(ReqByIdObj req);
        Task<LoanHeader> GetLoanByNo(ReqByCodeObj req);
        Task<List<LoanDetail>> GetLoanDetailsByBookId(ReqByIdObj bookId);
        Task<List<LoanDetail>> GetLoanDetailsByLoanHeaderId(ReqByIdObj req);
    }
}
