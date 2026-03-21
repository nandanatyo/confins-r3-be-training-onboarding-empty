using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.LoanDetail;
using AdIns.Template.DTO.Res.LoanHeader;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class LoanTrObService : ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<List<LoanHeader>> GetAllLoanWithDetails()
        {
            var loanHeader = await context.LoanHeader
                .Include(x => x.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .ToListAsync();

            return loanHeader;
        }

        public async Task<LoanHeader> GetLoanById(ReqByIdObj req)
        {
            LoanHeader loanHeader = await context.LoanHeader
                .Include(h => h.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.id);

            return loanHeader;
        }
        public async Task<LoanHeader> GetLoanByNo(ReqByCodeObj request)
        {
            LoanHeader loanHeader = await context.LoanHeader
                .Include(h => h.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .FirstOrDefaultAsync(x => x.LoanNo == request.code);

            return loanHeader;
        }

        public async Task<List<LoanDetail>> GetLoanDetailsByBookId(ReqByIdObj req)
        {
            var loanDetails = await context.LoanDetail
                .Where(x => x.BookId == req.id)
                .ToListAsync();

            return loanDetails;
        }
        public async Task<List<LoanDetail>> GetLoanDetailsByLoanHeaderId(ReqByIdObj req)
        {
            List<LoanDetail> loanDetails = await context.LoanDetail
                .Where(x => x.LoanHeaderId == req.id)
                .ToListAsync();

            return loanDetails;
        }
    }
}
