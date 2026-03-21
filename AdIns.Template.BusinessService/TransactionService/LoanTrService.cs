using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.LoanHeader;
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
    public class LoanTrService : BaseService, ILoanTrService
    {
        private TemplateContext context;
        private readonly IRepository repository;

        public LoanTrService(
            TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<LoanHeader> AddLoanHeaderAndDetail(ReqAddLoanDetailAndLoanHeaderObj req)
        {
            if (req == null || req.ListLoanDetailObj == null || !req.ListLoanDetailObj.Any())
            {
                throw new Exception("Loan detail cannot be empty");
            }

            if (req.LoanDate.Date > req.LoanDueDate.Date)
            {
                throw new Exception("Loan date cannot be greater than Due date");
            }

            LoanHeader newLoanHeader = new LoanHeader()
            {
                LoanNo = await GenerateLoanCode(),
                LoanDate = req.LoanDate,
                LoanDueDate = req.LoanDueDate,
                Status = "Active",
                LoanDetails = new List<LoanDetail>()
            };

            foreach (var item in req.ListLoanDetailObj)
            {
                Book book = await context.Book.FirstOrDefaultAsync(x => x.BookId == item.BookId);

                if (book == null)
                {
                    throw new Exception("Book not found");
                }

                // VALIDATION 1: STOCK must not be 0
                if (book.StockAvailable <= 0)
                {
                    throw new Exception($"Book {book.BookTitle} is out of stock");
                }

                // REDUCE STOCK
                book.StockAvailable -= 1;

                LoanDetail detail = new LoanDetail()
                {
                    BookId = book.BookId,
                    LoanHeaderId = newLoanHeader.LoanHeaderId
                };

                newLoanHeader.LoanDetails.Add(detail);
            }

            await repository.AddAsync(newLoanHeader);
            await repository.SaveChangesAsync();

            return newLoanHeader;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ReturnLoan(ReqByIdObj req)
        {
            LoanHeader loan = await context.LoanHeader.FirstOrDefaultAsync(x => x.LoanHeaderId == req.Id);

            if (loan == null)
            {
                throw new Exception("Loan not found");
            }

            loan.Status = "Finished";

            int lateDays = (DateTime.Now.Date - loan.LoanDueDate.Date).Days;

            if (lateDays > 0)
            {
                loan.FineAmount = lateDays * 5000;
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoan(ReqByIdObj req)
        {
            LoanHeader loan = await context.LoanHeader
                .Where(x => x.LoanHeaderId == req.Id)
                .Select(x => new LoanHeader
                {
                    LoanHeaderId = x.LoanHeaderId,
                    LoanDetails = x.LoanDetails
                })
                .FirstOrDefaultAsync();

            if (loan == null)
            {
                throw new Exception("Loan not found");
            }

            //RETURN STOCK
            foreach (var detail in loan.LoanDetails)
            {
                Book book = await context.Book.FirstOrDefaultAsync(x => x.BookId == detail.BookId);

                book.StockAvailable += 1;
            }

            repository.Remove(loan);
            await repository.SaveChangesAsync();
        }

        private async Task<string> GenerateLoanCode()
        {
            int count = await context.LoanHeader.CountAsync();
            return $"LN{(count + 1).ToString("D5")}";
        }

    }
}