using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanHeaderTrService : BaseService, ILoanHeaderTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;
        private readonly IBookTrObService iBookTrObService;

        public LoanHeaderTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            ILoanHeaderTrObService iLoanHeaderTrObService, IBookTrObService iBookTrObService, 
            IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<LoanHeader> AddEditLoanHeader(ReqAddEditLoanObj req)
        {
            //validasi stock available sudah dari querypaging
            LoanHeader lh = new LoanHeader();
            if (!string.IsNullOrWhiteSpace(req.LoanNo))
            {
                lh = await iLoanHeaderTrObService.GetLoanHeaderEntByLoanNo(new ReqByStringObj { Str = req.LoanNo });
                if(lh == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Loan with code {req.LoanNo} not found" });
                }
                //edit (return)
                //return date, loan date, due date
                lh.BorrowerName = req.BorrowerName;
                lh.LoanDate = (DateTime) req.LoanDate;
                lh.LoanDueDate = (DateTime) req.LoanDueDate;
                lh.ReturnDate = req.ReturnDate;
                lh.Status = req.Status;
                if (req.ReturnDate != null && lh.Status == "Active")
                {
                    int fines = 5000 * Math.Max(0, (req.ReturnDate?.Subtract(lh.LoanDueDate).Days ?? 0));
                    lh.FineAmount = fines;
                    lh.Status = "Finished";
                    List<Book> LoanedBooks = await iBookTrObService.GetBookListEntByLoanNo(new ReqByStringObj { Str = req.LoanNo });
                    foreach (Book book in LoanedBooks)
                    {
                        book.StockAvailable += 1;
                    }
                }
            }
            else
            {
                req.LoanDate = DateTime.Now;
                if (req.LoanDate >= req.LoanDueDate)
                {
                    throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Loan date cannot be higher than due date" });
                }
                lh = new()
                {
                    LoanNo = await generateLoanCode(),
                    BorrowerName = req.BorrowerName,
                    LoanDate = DateTime.Now,
                    LoanDueDate = (DateTime)req.LoanDueDate,
                    ReturnDate = null,
                    Status = req.Status,
                    FineAmount = 0
                };
                foreach(var loan in req.Loans)
                {
                    if(loan.Stock <= 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { $"Book with id {loan.BookId} not available for loan" });
                    }
                    Book book = await iBookTrObService.GetBookEntById(new ReqByIdObj { Id = loan.BookId });
                    if(book == null)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Book with id {loan.BookId} not found" });
                    }
                    if(book.StockAvailable <= 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { $"Book with id {loan.BookId} not available for loan" });
                    }
                    book.StockAvailable -= 1;
                    LoanDetail ld = new()
                    {
                        BookId = book.BookId,
                    };
                    lh.LoanHeader_LoanDetails.Add(ld);
                }
                await repository.AddAsync(lh);
            }
            try
            {
                await repository.SaveChangesAsync();
                return lh;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoan(ReqByStringObj req)
        {
            LoanHeader lh = await iLoanHeaderTrObService.GetLoanHeaderEntByLoanNo(new ReqByStringObj { Str = req.Str });
            if(lh == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Loan with code {req.Str} not found" });
            }
            List<Book> loanedBooks = await iBookTrObService.GetBookListEntByLoanNo(new ReqByStringObj { Str = req.Str });
            foreach (Book book in loanedBooks)
            {
                book.StockAvailable += 1;
            }
            List<LoanDetail> loanDetails = await iLoanHeaderTrObService.GetListLoanDetailByLoanHeaderId(new ReqByIdObj { Id = lh.LoanHeaderId });
            List<object> objectCasted = loanDetails.Cast<Object>().ToList();

            try
            {
                repository.RemoveRange(objectCasted);
                lh.LoanHeader_LoanDetails.Clear();
                repository.Remove(lh);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private async Task<string> generateLoanCode()
        {
            long? latestId = await context.LoanHeader
                .OrderByDescending(x => x.LoanHeaderId)
                .Select(x => x.LoanHeaderId)
                .FirstOrDefaultAsync();
            long nextId = (latestId ?? 0) + 1;
            string loanNo = "LN" + nextId.ToString("D8");
            return loanNo;
        }
    }
}
