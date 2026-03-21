using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanTrService : BaseService, ILoanTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ILoanTrObService iLoanTrObService;

        public LoanTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor,
            ILoanTrObService iLoanTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = iLoanTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditRange(ReqAddEditLoanObj req)
        {
            if (req.loan_date > req.loan_due_date)
                throw new Exception("Loan date tidak boleh lebih dari due date");

            LoanHeader header;

            if (req.loan_header_id == null)
            {
                header = new LoanHeader
                {
                    LoanNo = await iLoanTrObService.GenerateLoanNo(),
                    BorrowerName = req.borrower_name,
                    LoanDate = req.loan_date ?? DateTime.Now,
                    LoanDueDate = req.loan_due_date,
                    Status = "Active",
                    LoanHeader_LoanDetails = new List<LoanDetail>()
                };

                await repository.AddAsync(header);
            }
            else
            {
                header = await context.LOAN_HEADER
                    .Include(x => x.LoanHeader_LoanDetails)
                    .FirstOrDefaultAsync(x => x.LoanHeaderId == req.loan_header_id);

                if (header == null)
                    throw new Exception("Loan tidak ditemukan");


                foreach (var d in header.LoanHeader_LoanDetails)
                {
                    var book = await context.BOOK.FindAsync(d.BookId);
                    book.StockAvailable += 1;
                }

                context.LOAN_DETAIL.RemoveRange(header.LoanHeader_LoanDetails);

                header.BorrowerName = req.borrower_name;
                header.LoanDueDate = req.loan_due_date;
            }

            foreach (var d in req.details)
            {
                var book = await context.BOOK
                    .FirstOrDefaultAsync(x => x.BookId == d.book_id);

                if (book.StockAvailable <= 0)
                    throw new Exception($"Stock buku {book.BookTitle} habis");

                book.StockAvailable -= 1;

                header.LoanHeader_LoanDetails.Add(new LoanDetail
                {
                    BookId = d.book_id
                });
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteRange(ReqByNoObj req)
        {
            var header = await context.LOAN_HEADER
                .Include(x => x.LoanHeader_LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanNo== req.no);

            if (header == null)
                throw new Exception("Loan tidak ditemukan");


            foreach (var d in header.LoanHeader_LoanDetails)
            {
                var book = await context.BOOK.FindAsync(d.BookId);
                book.StockAvailable += 1;
            }

            context.LOAN_DETAIL.RemoveRange(header.LoanHeader_LoanDetails);
            context.LOAN_HEADER.Remove(header);


            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ReturnLoan(ReqReturnLoanObj req)
        {
            var header = await context.LOAN_HEADER
                .Include(x => x.LoanHeader_LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanNo == req.LOAN_NO);

            if (header == null)
                throw new Exception("Loan tidak ditemukan");

            if (header.Status == "Finished")
                throw new Exception("Loan sudah dikembalikan");

            if (req.RETURN_DATE < header.LoanDueDate)
                throw new Exception("Return date tidak valid");

            header.ReturnDate = req.RETURN_DATE;
            header.Status = "Finished";

            foreach (var d in header.LoanHeader_LoanDetails)
            {
                var book = await context.BOOK
                    .FirstOrDefaultAsync(x => x.BookId == d.BookId);

                book.StockAvailable += 1;
            }

            if (header.ReturnDate > header.LoanDueDate)
            {
                int lateDays = (header.ReturnDate.Value - header.LoanDueDate).Days;
                header.FineAmount = lateDays * 5000;
            }
            else
            {
                header.FineAmount = 0;
            }

            await repository.SaveChangesAsync();
        }
    }
}