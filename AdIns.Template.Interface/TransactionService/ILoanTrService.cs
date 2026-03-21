using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.LoanHeader;
using AdIns.Template.DTO.Res.LoanHeader;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ILoanTrService 
    {
        Task AddLoan(ReqAddLoanHeader req);
        Task EditLoan(ReqEditLoanHeader req);
        Task<LoanHeader> DeleteLoan(ReqByCodeObj req);
        Task ReturnLoan(ReqReturnLoanHeader req);
        Task<ResListLoanHeader> GetAllLoan();
        Task<ResLoanHeader> GetLoanByNo(ReqByCodeObj req);
        Task<ResLoanHeader> GetLoanById(ReqByIdObj req);
    }
}
