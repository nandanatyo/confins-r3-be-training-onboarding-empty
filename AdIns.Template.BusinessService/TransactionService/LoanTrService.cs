using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanTrService : BaseService, ILoanTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ILoanTrObService iLoanTrObService;

        public LoanTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            ILoanTrObService iLoanTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = iLoanTrObService;
        }

        // ADD LOAN (MULTI BOOK)
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanObj> AddLoan(ReqAddLoanObj req)
        {
            if (req.LoanDueDate < req.LoanDate)
                throw new AdInsCustomException(ExceptionConstant.INVALID_LOAN_DATE);

            string loanNo = GenerateLoanNo();

            LoanHeader header = new LoanHeader
            {
                LoanNo = loanNo,
                BorrowerName = req.BorrowerName,
                LoanDate = req.LoanDate,
                LoanDueDate = req.LoanDueDate,
                Status = LoanStatusConstant.ACTIVE,
                FineAmount = 0
            };

            foreach (var d in req.Details)
            {
                var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == d.BookId);

                if (book == null)
                    throw new AdInsCustomException(ExceptionConstant.BOOK_NOT_FOUND);

                if (book.StockAvailable <= 0)
                    throw new AdInsCustomException(ExceptionConstant.STOCK_EMPTY);

                // reduce stock
                book.StockAvailable -= 1;

                header.LoanDetails.Add(new LoanDetail
                {
                    BookId = d.BookId
                });
            }

            await repository.AddAsync(header);
            await repository.SaveChangesAsync();

            return await MapToResponse(header.LoanHeaderId);
        }

        // RETURN LOAN
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanObj> ReturnLoan(ReqReturnLoanObj req)
        {
            var loan = await context.LoanHeaders
                .Include(x => x.LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.LoanHeaderId);

            if (loan == null)
                throw new AdInsCustomException(ExceptionConstant.LOAN_NOT_FOUND);

            if (loan.Status == LoanStatusConstant.FINISHED)
                return await MapToResponse(loan.LoanHeaderId);

            loan.ReturnDate = req.ReturnDate;
            loan.Status = LoanStatusConstant.FINISHED;

            // Fine calculation
            if (req.ReturnDate > loan.LoanDueDate)
            {
                int lateDays = (req.ReturnDate.Date - loan.LoanDueDate.Date).Days;
                loan.FineAmount = lateDays * 5000;
            }

            // Return stock
            foreach (var d in loan.LoanDetails)
            {
                var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == d.BookId);
                if (book != null)
                    book.StockAvailable += 1;
            }

            await repository.SaveChangesAsync();

            return await MapToResponse(loan.LoanHeaderId);
        }

        // DELETE LOAN
        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoan(ReqGetByIdObj req)
        {
            var loan = await context.LoanHeaders
                .Include(x => x.LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.Id);

            if (loan == null)
                throw new AdInsCustomException(ExceptionConstant.LOAN_NOT_FOUND);

            // return stock
            foreach (var d in loan.LoanDetails)
            {
                var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == d.BookId);
                if (book != null)
                    book.StockAvailable += 1;
            }

            context.LoanDetails.RemoveRange(loan.LoanDetails);
            context.LoanHeaders.Remove(loan);

            await repository.SaveChangesAsync();
        }

        private string GenerateLoanNo()
        {
            const string prefix = "LN";

            string unique = DateTime.Now.ToString("yyMMddHHmmss");

            return $"{prefix}{unique}";
        }
        private async Task<ResLoanObj> MapToResponse(long id)
        {
            return await context.LoanHeaders
                .Include(x => x.LoanDetails)
                .ThenInclude(d => d.Book)
                .Where(x => x.LoanHeaderId == id)
                .Select(x => new ResLoanObj
                {
                    LoanHeaderId = x.LoanHeaderId,
                    LoanNo = x.LoanNo,
                    BorrowerName = x.BorrowerName,
                    LoanDate = x.LoanDate,
                    LoanDueDate = x.LoanDueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.Status,
                    FineAmount = x.FineAmount,
                    Details = x.LoanDetails.Select(d => new ResLoanDetailObj
                    {
                        LoanDetailId = d.LoanDetailId,
                        BookId = d.BookId,
                        BookTitle = d.Book.BookTitle
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}