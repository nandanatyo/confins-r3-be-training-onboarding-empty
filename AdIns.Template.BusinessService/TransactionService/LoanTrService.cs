using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Generic;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public LoanTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        // ADD + EDIT
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddEditLoan(ReqAddEditLoanObj req)
        {
            if (req.LoanDetails == null || !req.LoanDetails.Any())
                throw new Exception("Loan detail tidak boleh kosong");

            if (req.LoanDate > req.LoanDueDate)
                throw new Exception("Loan date tidak boleh lebih dari due date");

            // VALIDASI SEMUA STOCK DULU
            var bookIds = req.LoanDetails.Select(x => x.BookId).ToList();

            var books = await context.Book
                .Where(x => bookIds.Contains(x.BookId))
                .ToListAsync();

            foreach (var item in req.LoanDetails)
            {
                var book = books.FirstOrDefault(x => x.BookId == item.BookId);

                if (book == null)
                    throw new Exception($"Book dengan id {item.BookId} tidak ditemukan");

                if (book.StockAvailable <= 0)
                    throw new Exception($"Stock buku {book.BookTitle} habis");
            }

            // ADD
            if (req.LoanHeaderId == null || req.LoanHeaderId == 0)
            {
                LoanHeader header = new LoanHeader
                {
                    LoanNo = GenerateLoanNo(),
                    BorrowerName = req.BorrowerName,
                    LoanDate = req.LoanDate,
                    LoanDueDate = req.LoanDueDate,
                    Status = "Ongoing",
                    FineAmount = 0,
                    LoanDetails = new List<LoanDetail>()
                };

                foreach (var item in req.LoanDetails)
                {
                    var book = books.First(x => x.BookId == item.BookId);

                    // reduce stock
                    book.StockAvailable -= 1;

                    header.LoanDetails.Add(new LoanDetail
                    {
                        BookId = item.BookId
                    });
                }

                await repository.AddAsync(header);
            }
            else
            {
                // EDIT
                var header = await context.LoanHeader
                    .FirstOrDefaultAsync(x => x.LoanHeaderId == req.LoanHeaderId);

                if (header == null)
                    throw new Exception("Loan tidak ditemukan");

                // BALIKIN STOCK LAMA (kalau belum finished)
                var oldDetails = await context.LoanDetail
                    .Where(x => x.LoanHeaderId == req.LoanHeaderId)
                    .ToListAsync();

                if (header.Status != "Finished")
                {
                    foreach (var item in oldDetails)
                    {
                        var book = await context.Book
                            .FirstOrDefaultAsync(x => x.BookId == item.BookId);

                        if (book != null)
                            book.StockAvailable += 1;
                    }
                }

                // delete old details
                context.LoanDetail.RemoveRange(oldDetails);

                // INSERT DETAIL BARU
                foreach (var item in req.LoanDetails)
                {
                    var book = books.First(x => x.BookId == item.BookId);

                    if (book.StockAvailable <= 0)
                        throw new Exception($"Stock buku {book.BookTitle} habis");

                    book.StockAvailable -= 1;

                    context.LoanDetail.Add(new LoanDetail
                    {
                        LoanHeaderId = header.LoanHeaderId,
                        BookId = item.BookId
                    });
                }

                // update header basic
                header.BorrowerName = req.BorrowerName;
                header.LoanDate = req.LoanDate;
                header.LoanDueDate = req.LoanDueDate;

                // RETURN LOGIC
                if (req.ReturnDate != null)
                {
                    header.ReturnDate = req.ReturnDate.Value;
                    header.Status = "Finished";

                    if (header.ReturnDate > header.LoanDueDate)
                    {
                        int lateDays = (header.ReturnDate.Value - header.LoanDueDate).Days;
                        header.FineAmount = lateDays * 5000;
                    }
                    else
                    {
                        header.FineAmount = 0;
                    }
                }
            }
            
            await repository.SaveChangesAsync();
            return new ResponseSuccessObj();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteLoan(ReqByIdObj req)
        {
            var header = await context.LoanHeader
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.id);

            if (header == null)
                throw new Exception("Loan tidak ditemukan");

            var details = await context.LoanDetail
                .Where(x => x.LoanHeaderId == req.id)
                .ToListAsync();

            // BALIKIN STOCK (kalau belum finished)
            if (header.Status != "Finished")
            {
                foreach (var item in details)
                {
                    var book = await context.Book
                        .FirstOrDefaultAsync(x => x.BookId == item.BookId);

                    if (book != null)
                        book.StockAvailable += 1;
                }
            }

            context.LoanDetail.RemoveRange(details);
            context.LoanHeader.Remove(header);

            await repository.SaveChangesAsync();

            return new ResponseSuccessObj();
        }
        private string GenerateLoanNo()
        {
            return "LN" + DateTime.Now.ToString("yyMMddHH");
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddEditLoanRange(ReqAddEditLoanRangeObj req)
        {
            if (req.Loans == null || !req.Loans.Any())
                throw new Exception("Loan list tidak boleh kosong");

            foreach (var loan in req.Loans)
            {
                await AddEditLoan(loan); // reuse method lama
            }

            return new ResponseSuccessObj();
        }
    }
}