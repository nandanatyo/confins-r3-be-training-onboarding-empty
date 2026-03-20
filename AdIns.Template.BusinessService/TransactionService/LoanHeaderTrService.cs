using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanHeaderTrService : BaseService, ILoanHeaderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;

        public LoanHeaderTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ILoanHeaderTrObService iLoanHeaderTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<LoanHeader> AddEditRangeLoanHeaderLoanDetail(ReqAddEditRangeLoanHeaderLoanDetailObj req)
        {
            if (req.ListLoanDetail == null || !req.ListLoanDetail.Any())
                throw new AdInsCustomException(ExceptionConstant.LOAN_DETAIL_EMPTY);

            if (req.LoanDate > req.LoanDueDate)
                throw new AdInsCustomException(ExceptionConstant.INVALID_LOAN_DATE);

            try
            {
                LoanHeader result;

                ReqByNoObj reqByNo = new ReqByNoObj { No = req.LoanNo };
                LoanHeader existing = string.IsNullOrEmpty(req.LoanNo)
                    ? null
                    : await iLoanHeaderTrObService.GetLoanHeaderByLoanNo(reqByNo);

                // ADD
                if (existing == null)
                {
                    LoanHeader newLoan = new LoanHeader
                    {
                        LoanNo = await GenerateLoanNo(),
                        BorrowerName = req.BorrowerName,
                        LoanDate = req.LoanDate,
                        LoanDueDate = req.LoanDueDate,
                        Status = CommonConstant.LOAN_ACTIVE,
                        FineAmount = 0
                    };

                    var bookIds = req.ListLoanDetail
                        .Select(x => x.BookId)
                        .Distinct()
                        .ToList();

                    var books = await context.Book
                        .Where(x => bookIds.Contains(x.BookId))
                        .ToListAsync();

                    foreach (var item in req.ListLoanDetail)
                    {
                        var book = books.FirstOrDefault(x => x.BookId == item.BookId);

                        if (book == null)
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"BookId: {item.BookId}" });

                        if (book.StockAvailable == 0)
                            throw new AdInsCustomException(ExceptionConstant.BOOK_STOCK_EMPTY);

                        book.StockAvailable -= 1;

                        LoanDetail detail = new LoanDetail
                        {
                            BookId = book.BookId
                        };

                        newLoan.LoanHeader_LoanDetails.Add(detail);
                    }

                    await repository.AddAsync(newLoan);
                    result = newLoan;
                }

                // EDIT
                else
                {
                    var oldDetails = context.LoanDetail
                        .Where(x => x.LoanHeaderId == existing.LoanHeaderId)
                        .ToList();

                    var newBookIds = req.ListLoanDetail.Select(x => x.BookId);

                    var allBookIds = oldDetails.Select(x => x.BookId)
                        .Union(newBookIds)
                        .Distinct()
                        .ToList();

                    var books = await context.Book
                        .Where(x => allBookIds.Contains(x.BookId))
                        .ToListAsync();

                    // balikin stock
                    foreach (var d in oldDetails)
                    {
                        var book = books.FirstOrDefault(x => x.BookId == d.BookId);
                        if (book != null)
                            book.StockAvailable += 1;
                    }

                    context.LoanDetail.RemoveRange(oldDetails);

                    existing.BorrowerName = req.BorrowerName;
                    existing.LoanDate = req.LoanDate;
                    existing.LoanDueDate = req.LoanDueDate;
                    existing.ReturnDate = req.ReturnDate;

                    foreach (var item in req.ListLoanDetail)
                    {
                        var book = books.FirstOrDefault(x => x.BookId == item.BookId);

                        if (book == null)
                            throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"BookId: {item.BookId}" });

                        if (book.StockAvailable == 0)
                            throw new AdInsCustomException(ExceptionConstant.BOOK_STOCK_EMPTY);

                        book.StockAvailable -= 1;

                        LoanDetail detail = new LoanDetail
                        {
                            BookId = book.BookId,
                            LoanHeaderId = existing.LoanHeaderId
                        };

                        existing.LoanHeader_LoanDetails.Add(detail);
                    }

                    // HANDLE RETURN
                    if (req.ReturnDate != null)
                    {
                        existing.Status = CommonConstant.LOAN_FINISHED;

                        if (req.ReturnDate > existing.LoanDueDate)
                        {
                            int daysLate = (req.ReturnDate.Value - existing.LoanDueDate).Days;
                            existing.FineAmount = daysLate * 5000;
                        }
                        else
                        {
                            existing.FineAmount = 0;
                        }
                    }

                    result = existing;
                }

                await repository.SaveChangesAsync();
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<bool> DeleteLoanHeaderLoanDetail(ReqByNoObj req)
        {
            LoanHeader loan = await context.LoanHeader
                .FirstOrDefaultAsync(x => x.LoanNo == req.No);

            if (loan == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"LoanNo: {req.No}" });

            var details = context.LoanDetail
                .Where(x => x.LoanHeaderId == loan.LoanHeaderId)
                .ToList();

            // anti N+1
            var bookIds = details.Select(x => x.BookId).Distinct().ToList();

            var books = await context.Book
                .Where(x => bookIds.Contains(x.BookId))
                .ToListAsync();

            foreach (var d in details)
            {
                var book = books.FirstOrDefault(x => x.BookId == d.BookId);
                if (book != null)
                    book.StockAvailable += 1;
            }

            context.LoanDetail.RemoveRange(details);
            context.LoanHeader.Remove(loan);

            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateLoanNo()
        {
            string loanNo;
            bool isExist;

            do
            {
                Random rnd = new Random();
                int number = rnd.Next(0, 99999999);
                loanNo = $"LN{number:D8}";

                isExist = await context.LoanHeader
                    .AnyAsync(x => x.LoanNo == loanNo);

            } while (isExist);

            return loanNo;
        }
    }
}
