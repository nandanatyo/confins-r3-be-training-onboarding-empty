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

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanByLoanNoObj> EditLoan(ReqEditLoanObj req)
        {
            if (string.IsNullOrEmpty(req.LoanNo))
                throw new AdInsCustomException("LOAN_NO_REQUIRED");

            var loan = await context.LoanHeaders
                .Include(x => x.LoanDetails)
                .ThenInclude(d => d.Book)
                .FirstOrDefaultAsync(x => x.LoanNo == req.LoanNo);

            if (loan == null)
                throw new AdInsCustomException("LOAN_NOT_FOUND");

            if (loan.Status == LoanStatusConstant.FINISHED)
                throw new AdInsCustomException("LOAN_ALREADY_RETURNED");

            // HANDLE LOAN DATE NULL
            var loanDate = req.LoanDate ?? (loan.LoanDate == default ? DateTime.UtcNow : loan.LoanDate);

            if (req.LoanDueDate < loanDate)
                throw new AdInsCustomException(ExceptionConstant.INVALID_LOAN_DATE);

            // BALIKIN STOCK LAMA
            foreach (var detail in loan.LoanDetails)
            {
                detail.Book.StockAvailable += 1;
            }

            // HAPUS DETAIL LAMA
            context.LoanDetails.RemoveRange(loan.LoanDetails);

            // CEK DUPLICATE BOOK
            if (req.BookIds.Count != req.BookIds.Distinct().Count())
                throw new AdInsCustomException("DUPLICATE_BOOK");

            // AMBIL BOOK BARU 
            var bookIds = req.BookIds.Select(b => b.Value).ToList();

            var books = await context.Books
                .Where(x => bookIds.Contains(x.BookId))
                .ToListAsync();

            if (books.Count != req.BookIds.Count)
                throw new AdInsCustomException("BOOK_NOT_FOUND");

            // CEK STOCK
            foreach (var book in books)
            {
                if (book.StockAvailable <= 0)
                    throw new AdInsCustomException(ExceptionConstant.STOCK_EMPTY);
            }

            // KURANGI STOCK BARU
            foreach (var book in books)
            {
                book.StockAvailable -= 1;
            }

            // INSERT DETAIL BARU
            var newDetails = books.Select(book => new LoanDetail
            {
                LoanHeaderId = loan.LoanHeaderId,
                BookId = book.BookId
            }).ToList();

            await context.LoanDetails.AddRangeAsync(newDetails);

            // UPDATE HEADER
            loan.BorrowerName = req.BorrowerName;
            loan.LoanDate = loanDate;
            loan.LoanDueDate = req.LoanDueDate;

            await repository.SaveChangesAsync();

            return await iLoanTrObService.GetByLoanNo(loan.LoanNo);
        }

        // ADD LOAN (MULTI BOOK)
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanObj> AddLoan(ReqAddLoanObj req)
        {
            var loanDate = req.LoanDate ?? DateTime.UtcNow;


            if (req.LoanDueDate < loanDate)
                throw new AdInsCustomException(ExceptionConstant.INVALID_LOAN_DATE);

            // CEK DUPLICATE BOOK
            var bookIds = req.Details.Select(x => x.BookId).ToList();
            if (bookIds.Count != bookIds.Distinct().Count())
                throw new AdInsCustomException("DUPLICATE_BOOK");

            // AMBIL SEMUA BOOK SEKALIGUS (ANTI N+1)
            var books = await context.Books
                .Where(x => bookIds.Contains(x.BookId))
                .ToListAsync();

            if (books.Count != bookIds.Count)
                throw new AdInsCustomException(ExceptionConstant.BOOK_NOT_FOUND);

            // CEK STOCK
            foreach (var book in books)
            {
                if (book.StockAvailable <= 0)
                    throw new AdInsCustomException(ExceptionConstant.STOCK_EMPTY);
            }

            string loanNo = GenerateLoanNo();

            LoanHeader header = new LoanHeader
            {
                LoanNo = loanNo,
                BorrowerName = req.BorrowerName,
                LoanDate = loanDate,
                LoanDueDate = req.LoanDueDate,
                Status = LoanStatusConstant.ACTIVE,
                FineAmount = 0,
                LoanDetails = new List<LoanDetail>()
            };

            // KURANGI STOCK + INSERT DETAIL
            foreach (var book in books)
            {
                book.StockAvailable -= 1;

                header.LoanDetails.Add(new LoanDetail
                {
                    BookId = book.BookId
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