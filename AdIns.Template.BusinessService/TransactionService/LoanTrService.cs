using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.LoanDetail;
using AdIns.Template.DTO.Req.LoanHeader;
using AdIns.Template.DTO.Res.Book;
using AdIns.Template.DTO.Res.LoanDetail;
using AdIns.Template.DTO.Res.LoanHeader;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Amazon.Runtime.Telemetry.Tracing;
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
        private readonly ILoanTrObService iLoanTrObService;
        private readonly IBookTrObService iBookTrObService;
        public LoanTrService(TemplateContext context, Func<BaseDbContext, IRepository>
                            repository, ILoanTrObService iLoanTrObService, IBookTrObService iBookTrObService,
                            IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanTrObService = iLoanTrObService;
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddLoan(ReqAddLoanHeader req)
        {
            if (req == null || req.LoanBookDetails == null || !req.LoanBookDetails.Any())
                throw new Exception(CommonConstant.INVALID_REQUEST);

            if (req.LoanDate > req.LoanDueDate)
                throw new Exception(ExceptionConstant.INVALID_LOAN_DATE);

            string loanNo = await GenerateLoanNo();

            LoanHeader loanHeader = new LoanHeader
            {
                LoanNo = loanNo,
                BorrowerName = req.BorrowerName,
                LoanDate = req.LoanDate,
                LoanDueDate = req.LoanDueDate,
                Status = LoanStatusConstant.Borrowed,
                FineAmount = 0
            };

            await repository.AddAsync(loanHeader);

            foreach (var detailReq in req.LoanBookDetails)
            {
                Book book = await iBookTrObService.GetBookById(new ReqByIdObj { id = detailReq.BookId });

                if (book == null)
                    throw new Exception($"{ExceptionConstant.BOOK_NOT_FOUND}: {detailReq.BookId}");

                if (book.StockAvailable <= 0)
                    throw new Exception($"{ExceptionConstant.BOOK_STOCK_NOT_AVAILABLE}: {book.BookTitle}");

                book.StockAvailable -= 1;
                LoanDetail loanDetail = new LoanDetail
                {
                    Loan_Detail_Loan_Header = loanHeader,
                    BookId = book.BookId
                };

                await repository.AddAsync(loanDetail);
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<LoanHeader> DeleteLoan(ReqByCodeObj req)
        {
            LoanHeader loanHeader = await iLoanTrObService
                .GetLoanByNo(new ReqByCodeObj { code = req.code });

            if (loanHeader == null)
                throw new Exception(ExceptionConstant.LOAN_NOT_FOUND);

            List<LoanDetail> loanDetails = await iLoanTrObService
                .GetLoanDetailsByLoanHeaderId(new ReqByIdObj { id = loanHeader.LoanHeaderId });

            var bookIds = loanDetails.Select(x => x.BookId).Distinct().ToList();

            var books = await iBookTrObService.GetBooksByIds(bookIds);

            foreach (LoanDetail detail in loanDetails)
            {
                Book book = books.FirstOrDefault(b => b.BookId == detail.BookId);

                if (book != null)
                    book.StockAvailable += 1;
            }

            repository.RemoveRange(loanDetails.Cast<object>().ToList());
            repository.Remove(loanHeader);

            await repository.SaveChangesAsync();

            return loanHeader;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditLoan(ReqEditLoanHeader req)
        {
            LoanHeader loanHeader = await iLoanTrObService.GetLoanById(
                new ReqByIdObj { id = req.LoanHeaderId }
            );

            if (loanHeader == null)
                throw new Exception(ExceptionConstant.LOAN_NOT_FOUND);

            if (req.LoanDate > req.LoanDueDate)
                throw new Exception(ExceptionConstant.INVALID_LOAN_DATE);

            if (loanHeader.Loan_Header_Loan_Details != null)
            {
                foreach (LoanDetail oldDetail in loanHeader.Loan_Header_Loan_Details)
                {
                    Book book = await iBookTrObService.GetBookById(
                        new ReqByIdObj { id = oldDetail.BookId }
                    );

                    if (book != null)
                        book.StockAvailable += 1;
                }

                repository.RemoveRange(loanHeader.Loan_Header_Loan_Details.Cast<object>().ToList());
            }

            loanHeader.BorrowerName = req.BorrowerName;
            loanHeader.LoanDate = req.LoanDate;
            loanHeader.LoanDueDate = req.LoanDueDate;

            foreach (ReqLoanDetail detailReq in req.LoanBookDetails)
            {
                Book book = await iBookTrObService.GetBookById(
                    new ReqByIdObj { id = detailReq.BookId }
                );

                if (book == null)
                    throw new Exception($"{ExceptionConstant.BOOK_NOT_FOUND}: {detailReq.BookId}");

                if (book.StockAvailable <= 0)
                    throw new Exception($"{ExceptionConstant.BOOK_STOCK_NOT_AVAILABLE}: {book.BookTitle}");

                book.StockAvailable -= 1;

                LoanDetail newLoanDetail = new LoanDetail
                {
                    LoanHeaderId = loanHeader.LoanHeaderId,
                    BookId = book.BookId
                };

                await repository.AddAsync(newLoanDetail);
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ReturnLoan(ReqReturnLoanHeader req)
        {
            LoanHeader loanHeader = await iLoanTrObService.GetLoanByNo(
                new ReqByCodeObj { code = req.LoanHeaderNo }
            );

            if (loanHeader == null)
                throw new Exception(ExceptionConstant.LOANS_NOT_FOUND);

            if (loanHeader.Status == LoanStatusConstant.Finished)
                throw new Exception(ExceptionConstant.LOAN_ALREADY_RETURNED);

            loanHeader.ReturnDate = req.ReturnDate;
            loanHeader.Status = LoanStatusConstant.Finished;

            if (req.ReturnDate > loanHeader.LoanDueDate)
            {
                int lateDays = (req.ReturnDate - loanHeader.LoanDueDate).Days;
                loanHeader.FineAmount = lateDays * 5000;
            }

            var loanDetails = await iLoanTrObService
                .GetLoanDetailsByLoanHeaderId(new ReqByIdObj { id = loanHeader.LoanHeaderId });

            var bookIds = loanDetails
                .Select(x => x.BookId)
                .Distinct()
                .ToList();

            var books = await iBookTrObService.GetBooksByIds(bookIds);

            foreach (LoanDetail detail in loanDetails)
            {
                Book book = books.FirstOrDefault(b => b.BookId == detail.BookId);

                if (book != null)
                    book.StockAvailable += 1;
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateLoanNo()
        {
            try
            {
                const string prefix = CommonConstant.LOAN_PREFIX;

                var ms = await context.MasterSequences
                    .FirstOrDefaultAsync(x => x.SequenceName == CommonConstant.LOAN_SEQUENCE_NAME);

                int nextSeq;

                if (ms == null)
                {
                    nextSeq = 1;

                    ms = new MasterSequence
                    {
                        SequenceName = CommonConstant.LOAN_SEQUENCE_NAME,
                        MasterSeqNo = 0,
                        SequenceNo = nextSeq,
                        MasterSeqCode = prefix,

                        //UsrCrt = "",
                        //UsrUpd = "",
                        //DtmCrt = DateTime.Now,
                        //DtmUpd = DateTime.Now,
                        //IntegrityValue = Guid.NewGuid().ToString()
                    };

                    await repository.AddAsync(ms);
                }
                else
                {
                    ms.SequenceNo += 1;
                    nextSeq = ms.SequenceNo;

                    //ms.UsrUpd = "";
                    //ms.DtmUpd = DateTime.Now;
                }

                await repository.SaveChangesAsync();

                return $"{prefix}{nextSeq:D8}";
            }
            catch (Exception ex)
            {
                var inner = ex;
                while (inner.InnerException != null)
                    inner = inner.InnerException;

                throw new Exception($"[GenerateLoanNo ERROR] {inner.Message}", ex);
            }
        }

        public async Task<ResListLoanHeader> GetAllLoan()
        {
            var loanHeaders = await iLoanTrObService.GetAllLoanWithDetails();

            if (loanHeaders == null || !loanHeaders.Any())
            {
                throw new Exception(ExceptionConstant.LOANS_NOT_FOUND);
            }

            return new ResListLoanHeader
            {
                ListLoanObj = loanHeaders.Select(x => new ResLoanHeader
                {
                    LoanHeaderId = x.LoanHeaderId,
                    LoanNo = x.LoanNo,
                    BorrowerName = x.BorrowerName,
                    LoanDate = x.LoanDate,
                    LoanDueDate = x.LoanDueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.Status,
                    FineAmount = x.FineAmount,

                    LoanDetails = x.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                    {
                        BookId = d.BookId,
                        BookTitle = d.Loan_Detail_Book.BookTitle,
                        BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                    }).ToList()
                }).ToList()
            };
        }
        public async Task<ResLoanHeader> GetLoanByNo(ReqByCodeObj req)
        {
            LoanHeader loanHeader = await iLoanTrObService.GetLoanByNo(req);

            if (loanHeader == null)
            {
                throw new Exception(ExceptionConstant.LOANS_NOT_FOUND);
            }

            return new ResLoanHeader
            {
                LoanHeaderId = loanHeader.LoanHeaderId,
                LoanNo = loanHeader.LoanNo,
                BorrowerName = loanHeader.BorrowerName,
                LoanDate = loanHeader.LoanDate,
                LoanDueDate = loanHeader.LoanDueDate,
                ReturnDate = loanHeader.ReturnDate,
                Status = loanHeader.Status,
                FineAmount = loanHeader.FineAmount,
                LoanDetails = loanHeader.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                {
                    BookId = d.BookId,
                    BookTitle = d.Loan_Detail_Book.BookTitle,
                    BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                }).ToList()

            };
        }

        public async Task<ResLoanHeader> GetLoanById(ReqByIdObj req)
        {
            LoanHeader loanHeader = await iLoanTrObService.GetLoanById(req);

            if (loanHeader == null)
            {
                throw new Exception(ExceptionConstant.LOANS_NOT_FOUND);
            }

            return new ResLoanHeader
            {
                LoanHeaderId = loanHeader.LoanHeaderId,
                LoanNo = loanHeader.LoanNo,
                BorrowerName = loanHeader.BorrowerName,
                LoanDate = loanHeader.LoanDate,
                LoanDueDate = loanHeader.LoanDueDate,
                ReturnDate = loanHeader.ReturnDate,
                Status = loanHeader.Status,
                FineAmount = loanHeader.FineAmount,
                LoanDetails = loanHeader.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                {
                    BookId = d.BookId,
                    BookTitle = d.Loan_Detail_Book.BookTitle,
                    BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                }).ToList()

            };
        }
    }
}

