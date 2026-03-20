using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
        private IRepository repository;
        private ILoanTrObService iLoanTrObService;

        public LoanTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ILoanTrObService loanTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = loanTrObService;
        }

        public async Task AddEditLoan(ReqAddEditLoanHeaderObj request)
        {
            using var trx = await context.Database.BeginTransactionAsync();

            try
            {
                // VALIDASI
                if (request.LoanDate > request.LoanDueDate)
                    throw new Exception("Loan date tidak boleh lebih dari due date");

                LoanHeader loan;

                // ================= ADD =================
                if (request.LoanHeaderId == null)
                {
                    // Generate LOAN_NO → LN + 8 digit
                    var count = await context.LoanHeaders.CountAsync() + 1;
                    string loanNo = "LN" + count.ToString("D8");

                    loan = new LoanHeader
                    {
                        LoanNo = loanNo,
                        BorrowerName = request.BorrowerName,
                        LoanDate = request.LoanDate,
                        LoanDueDate = request.LoanDueDate,
                        Status = "Active",
                        FineAmount = 0
                    };

                    await repository.AddAsync(loan);
                    await repository.SaveChangesAsync();

                    foreach (var item in request.Details)
                    {
                        var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == item.BookId);

                        if (book == null)
                            throw new Exception("Book tidak ditemukan");

                        if (book.StockAvailable <= 0)
                            throw new Exception($"Stock buku {book.BookTitle} habis");

                        book.StockAvailable -= 1;

                        context.LoanDetails.Add(new LoanDetail
                        {
                            LoanHeaderId = loan.LoanHeaderId,
                            BookId = item.BookId
                        });
                    }
                }

                // ================= EDIT =================
                else
                {
                    loan = await context.LoanHeaders
                        .Include(x => x.LoanDetails)
                        .FirstOrDefaultAsync(x => x.LoanHeaderId == request.LoanHeaderId);

                    if (loan == null)
                        throw new Exception("Loan tidak ditemukan");

                    // Balikin stock lama dulu
                    foreach (var old in loan.LoanDetails)
                    {
                        var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == old.BookId);
                        if (book != null)
                            book.StockAvailable += 1;
                    }

                    context.LoanDetails.RemoveRange(loan.LoanDetails);

                    // Update header
                    loan.BorrowerName = request.BorrowerName;
                    loan.LoanDate = request.LoanDate;
                    loan.LoanDueDate = request.LoanDueDate;
                    loan.FineAmount = CalculateFine(loan.LoanDueDate, request.ReturnDate);

                    // Insert detail baru
                    foreach (var item in request.Details)
                    {
                        var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == item.BookId);

                        if (book == null)
                            throw new Exception("Book tidak ditemukan");

                        if (book.StockAvailable <= 0)
                            throw new Exception($"Stock buku {book.BookTitle} habis");

                        book.StockAvailable -= 1;

                        context.LoanDetails.Add(new LoanDetail
                        {
                            LoanHeaderId = loan.LoanHeaderId,
                            BookId = item.BookId
                        });
                    }
                }

                await repository.SaveChangesAsync();
                await trx.CommitAsync();
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }
        }

        private int CalculateFine(DateTime dueDate, DateTime? returnDate)
        {
            var compareDate = returnDate ?? DateTime.Now;

            if (compareDate <= dueDate)
                return 0;

            var daysLate = (compareDate.Date - dueDate.Date).Days;
            return daysLate * 5000;
        }

        public async Task DeleteLoan(ReqDeleteLoanHeaderObj req)
        {
            using var trx = await context.Database.BeginTransactionAsync();

            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.id
            };
            LoanHeader loan = iLoanTrObService.GetLoanById(reqByIdObj).Result;

            if (loan == null)
                throw new Exception("Loan tidak ditemukan");

            foreach (var detail in loan.LoanDetails)
            {
                var book = await context.Books.FirstOrDefaultAsync(x => x.BookId == detail.BookId);

                if (book != null)
                    book.StockAvailable += 1;
            }

            context.LoanDetails.RemoveRange(loan.LoanDetails);
            context.LoanHeaders.Remove(loan);

            await repository.SaveChangesAsync();
            await trx.CommitAsync();
        }
    }
}
