using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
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
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanTrService : BaseService, ILoanTrService
    {
        TemplateContext context;
        IRepository repository;
        ILoanTrObService iLoanTrObService;
        IBookTrObService iBookTrObService;
        public LoanTrService(TemplateContext context, 
            Func<BaseDbContext, IRepository> repository,
            ILoanTrObService iLoanTrObService,
            IBookTrObService iBookTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = iLoanTrObService;
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanObj> AddLoan(ReqAddLoanObj request)
        {
            if(request.LoanDate > request.DueDate)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Loan Date cannot be after Due Date!" });
            }

            string newLoanNo = await GenerateLoanNo();

            LoanHeader newLoan = new LoanHeader()
            {
                LoanNo = newLoanNo,
                BorrowerName = request.BorrowerName,
                LoanDate = DateTime.Now,
                LoanDueDate = request.DueDate,
                Status = "Active",
                FineAmount = 0,
                LoanDetails = new List<LoanDetail>()
            };

            foreach (var detailReq in request.Books)
            {
                ReqByIdObj bookReq = new ReqByIdObj { Id = detailReq.BookId };
                var book = await iBookTrObService.GetBookByBookId(bookReq);

                if (book == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Book ID {detailReq.BookId}" });
                }

                if (book.StockAvailable <= 0)
                {
                    throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { $"Book '{book.BookTitle}' is out of stock!" });
                }

                book.StockAvailable -= 1;
                await repository.SaveChangesAsync();

                LoanDetail newDetail = new LoanDetail()
                {
                    BookId = book.BookId
                };

                newLoan.LoanDetails.Add(newDetail);
            }

            try
            {
                await repository.AddAsync(newLoan);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResLoanObj
            {
                LoanHeaderId = newLoan.LoanHeaderId,
                LoanNo = newLoan.LoanNo,
                BorrowerName = newLoan.BorrowerName,
                Status = newLoan.Status,
                Books = newLoan.LoanDetails.Select(d => new ResLoanBookDetailObj
                {
                    BookId = d.BookId,
                    BookTitle = d.Books.BookTitle,
                    BookAuthorName = d.Books.BookAuthorName,
                }).ToList()
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoan(ReqByLoanNo request)
        {
            var existingLoan = await context.LoanHeader
                .Include(lh => lh.LoanDetails)
                .Where(lh => lh.LoanNo == request.LoanNo)
                .FirstOrDefaultAsync();

            if(existingLoan == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"LoanNo {request.LoanNo}" });
            }

            try
            {
                if (existingLoan.Status != "Finished" && existingLoan.LoanDetails != null)
                {
                    foreach (var detail in existingLoan.LoanDetails)
                    {
                        var book = await context.Book
                            .FirstOrDefaultAsync(b => b.BookId == detail.BookId);

                        if (book != null)
                        {
                            book.StockAvailable += 1;
                        }
                    }
                }

                if (existingLoan.LoanDetails != null && existingLoan.LoanDetails.Any())
                {
                    var detailsToRemove = existingLoan.LoanDetails.Cast<object>().ToList();
                    repository.RemoveRange(detailsToRemove);

                    existingLoan.LoanDetails.Clear();
                }

                repository.Remove(existingLoan);

                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResLoanObj> ReturnLoan(ReqEditLoanObj request)
        {
            var loanHeader = await context.LoanHeader
                .Include(lh => lh.LoanDetails)
                .Where(lh => lh.LoanHeaderId == request.LoanHeaderId)
                .FirstOrDefaultAsync();

            if (loanHeader == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Loan record" });
            }

            if (loanHeader.Status == "Finished")
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATA, new[] { "This loan has already been returned." });
            }

            loanHeader.Status = "Finished";
            loanHeader.ReturnDate = request.ReturnDate;

            int totalFine = 0;
            if (loanHeader.ReturnDate > loanHeader.LoanDueDate)
            {
                TimeSpan timeDiff = loanHeader.ReturnDate.Value - loanHeader.LoanDueDate;
                int daysLate = timeDiff.Days;

                if (daysLate > 0)
                {
                    totalFine = daysLate * CommonConstant.LATE_FEE;
                }
            }
            loanHeader.FineAmount = totalFine;

            foreach (var detail in loanHeader.LoanDetails)
            {
                ReqByIdObj reqBookById = new ReqByIdObj
                {
                    Id = detail.BookId
                };

                Book book = await iBookTrObService.GetBookByBookId(reqBookById);

                if (book != null)
                {
                    book.StockAvailable += 1;
                }
            }

            try
            {
                await context.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
            return new ResLoanObj
            {
                LoanHeaderId = loanHeader.LoanHeaderId,
                LoanNo = loanHeader.LoanNo,
                BorrowerName = loanHeader.BorrowerName,
                LoanDate = loanHeader.LoanDate,
                LoanDueDate = loanHeader.LoanDueDate,
                ReturnDate = loanHeader.ReturnDate ?? DateTime.MinValue,
                Status = loanHeader.Status,
                FineAmount = loanHeader.FineAmount
            };
        }

        private async Task<string> GenerateLoanNo()
        {
            string lastLoanNo = await iLoanTrObService.GetLastLoanNo();
            int nextSeq = 1;

            if (!string.IsNullOrEmpty(lastLoanNo))
            {
                if (int.TryParse(lastLoanNo.Substring(2), out int lastSeq))
                {
                    nextSeq = lastSeq + 1;
                }
            }

            return $"LN{nextSeq:D8}";
        }
    }
}
