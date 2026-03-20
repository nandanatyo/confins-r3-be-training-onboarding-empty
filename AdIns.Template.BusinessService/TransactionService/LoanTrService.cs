using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.loandetail;
using AdIns.Template.DTO.Request.loanheader;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Moq;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class LoanTrService : BaseService, ILoanTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly ILoanTrObService iLoanTrObService;
        private readonly IBookTrObService iBookTrObService;
        public LoanTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
        Func<BaseDbContext, IRepository> repository, ILoanTrObService iLoanTrObService, IBookTrObService iBookTrObService)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = iLoanTrObService;
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<LoanHeader> AddEditLoan(ReqAddEditLoanHeaderObj req)
        {
            if (req.LoanDate > req.LoanDueDate)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE, new[] { "Loan Data" });
            }

            if (req.Status != "Active" && req.Status != "Finished")
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE, new[] { "Loan Status" });
            }

            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.LoanHeaderId
            };

            LoanHeader existingLoan = await iLoanTrObService.GetLoanHeaderByLoanHeaderId(reqById);
            LoanHeader loanResults;

            if(existingLoan == null)
            {
                LoanHeader addLoan = new LoanHeader()
                {
                    BorrowerName = req.BorrowerName,
                    LoanDate = req.LoanDate,
                    LoanDueDate = req.LoanDueDate,
                    Status = "ACTIVE",
                    FineAmt = 0,
                    LoanNo = await GenerateLoanCodeAsync()
                };

                foreach(var details in req.ListLoanDetail)
                {
                    Book book = await iBookTrObService.GetBookByBookId(new ReqByIdObj { id = details.BookId });

                    if (book == null || book.StockAvailable <= 0)
                    {
                        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                    }

                    book.StockAvailable -= 1;
                    LoanDetail newLoanDetail = new LoanDetail()
                    {
                        BookId = book.BookId
                    };
                    addLoan.LoanHeader_LoanDetail.Add(newLoanDetail);
                }
                await repository.AddAsync(addLoan);
                loanResults = addLoan;
            } else
            {
                existingLoan.BorrowerName = req.BorrowerName;
                existingLoan.LoanDate = req.LoanDate;
                existingLoan.LoanDueDate = req.LoanDueDate;
                existingLoan.ReturnDate = req.ReturnDate;

                if (existingLoan.ReturnDate != null)
                {
                    existingLoan.Status = "Finished";

                    if (existingLoan.ReturnDate > existingLoan.LoanDueDate)
                    {
                        int lateDays = (existingLoan.ReturnDate.Value.Date - existingLoan.LoanDueDate.Date).Days;
                        existingLoan.FineAmt = lateDays * 5000;
                    }
                    foreach (var detail in existingLoan.LoanHeader_LoanDetail)
                    {
                        var book = await context.Book.FindAsync(detail.BookId);
                        if (book != null)
                        {
                            book.StockAvailable += 1;
                        }
                    }
                }

                var existingDetails = context.LoanDetail.Where(x => x.LoanHeaderId == existingLoan.LoanHeaderId).ToList();
                if (existingDetails.Any())
                {
                    context.LoanDetail.RemoveRange(existingDetails);
                }

                List<ReqLoanDetailObj> ListReq = req.ListLoanDetail;
                foreach(ReqLoanDetailObj LoanDetailObj in ListReq)
                {
                    LoanDetail newLoanDetail = new LoanDetail()
                    {
                        LoanHeaderId = LoanDetailObj.LoanHeaderId,
                        BookId = LoanDetailObj.BookId
                    };
                    existingLoan.LoanHeader_LoanDetail.Add(newLoanDetail);
                }


                loanResults = existingLoan;
            }

            try
            {
                await repository.SaveChangesAsync();
                return loanResults;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private async Task<string> GenerateLoanCodeAsync()
        {
            var lastLoan = await context.LoanHeader
                .OrderByDescending(l => l.LoanHeaderId)
                .FirstOrDefaultAsync();

            int nextNumber = lastLoan != null ? int.Parse(lastLoan.LoanNo.Substring(2)) + 1 : 1;
            return $"LN{nextNumber:D6}";
        }

        public async Task DeleteLoan(ReqDeleteLoanObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = req.LoanHeaderId
            };

            LoanHeader loan = await iLoanTrObService.GetLoanHeaderByLoanHeaderId(reqById);

            if (loan == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Loan" });
            }

            foreach (var det in loan.LoanHeader_LoanDetail)
            {
                Book book = await iBookTrObService.GetBookByBookId(new ReqByIdObj { id = det.BookId });

                if (book != null)
                {
                    book.StockAvailable += 1;
                    await repository.AddAsync(book);
                }
            }
            repository.Remove(loan);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
