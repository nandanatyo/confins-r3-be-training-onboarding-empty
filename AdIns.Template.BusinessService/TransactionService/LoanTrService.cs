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
