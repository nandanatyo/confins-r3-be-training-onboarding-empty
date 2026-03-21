using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Loan;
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
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        TemplateContext context;
        public LoanTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<string> GetLastLoanNo()
        {
            var lastLoan = await context.LoanHeader
                .OrderByDescending(x => x.LoanNo)
                .Select(x => x.LoanNo)
                .FirstOrDefaultAsync();

            return lastLoan;
        }

        public async Task<ResLoanObj> GetLoanByLoanNo(ReqByLoanNo request)
        {
            var loan = await context.LoanHeader
            .Include(lh => lh.LoanDetails)
            .ThenInclude(ld => ld.Books)
            .Where(lh => lh.LoanNo == request.LoanNo)
            .AsNoTracking()
            .Select(lh => new ResLoanObj
                {
                    LoanHeaderId = lh.LoanHeaderId,
                    LoanNo = lh.LoanNo,
                    BorrowerName = lh.BorrowerName,
                    LoanDate = lh.LoanDate,
                    LoanDueDate = lh.LoanDueDate,
                    ReturnDate = lh.ReturnDate ?? DateTime.MinValue,
                    Status = lh.Status,
                    FineAmount = lh.FineAmount,
                    Books = lh.LoanDetails.Select(ld => new ResLoanBookDetailObj
                    {
                        BookId = ld.BookId,
                        BookTitle = ld.Books.BookTitle,
                        BookAuthorName = ld.Books.BookAuthorName
                    }).ToList()
                }).FirstOrDefaultAsync();

            if (loan == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Loan Number not found." });
            }

            return loan;
        }
    }
}
