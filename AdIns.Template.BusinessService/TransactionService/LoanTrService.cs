using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.LoanHeader;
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
            if (req == null || req.Details == null || !req.Details.Any())
                throw new Exception("Invalid request");

            if (req.LoanDate > req.LoanDueDate)
                throw new Exception("Loan date cannot be greater than due date");

            var loanNo = await GenerateLoanNo();

            var header = new LoanHeader
            {
                LoanNo = loanNo,
                BorrowerName = req.BorrowerName,
                LoanDate = req.LoanDate,
                LoanDueDate = req.LoanDueDate,
                Status = LoanStatusConstant.Borrowed,
                FineAmount = 0
            };

            await repository.AddAsync(header);

            foreach (var detailReq in req.Details)
            {
                var book = await iBookTrObService.GetBookById(new ReqByIdObj { id = detailReq.BookId });

                if (book == null)
                    throw new Exception($"Book not found: {detailReq.BookId}");

                if (book.StockAvailable <= 0)
                    throw new Exception($"Stock not available for book: {book.BookTitle}");

                book.StockAvailable -= 1;
                var detail = new LoanDetail
                {
                    Loan_Detail_Loan_Header = header,
                    BookId = book.BookId
                };

                await repository.AddAsync(detail);
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteLoanRange(ReqDeleteLoanHeaderRange req)
        {
            if (req.LoanHeaderIds == null || !req.LoanHeaderIds.Any())
                throw new Exception("Invalid request");

            var headers = await context.LoanHeader
                .Include(x => x.Loan_Header_Loan_Details)
                .Where(x => req.LoanHeaderIds.Contains(x.LoanHeaderId))
                .ToListAsync();

            foreach (var header in headers)
            {
                foreach (var detail in header.Loan_Header_Loan_Details)
                {
                    var book = await context.Book
                        .FirstOrDefaultAsync(x => x.BookId == detail.BookId);

                    if (book != null)
                        book.StockAvailable += 1;
                }

                context.LoanDetail.RemoveRange(header.Loan_Header_Loan_Details);
                context.LoanHeader.Remove(header);
            }

            await context.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditLoan(ReqEditLoanHeader req)
        {
            var loanHeader = await iLoanTrObService.GetLoanWithDetails(
                new ReqByIdObj { id = req.LoanHeaderId }
            );

            if (loanHeader == null)
                throw new Exception("Loan not found");

            if (req.LoanDate > req.LoanDueDate)
                throw new Exception("Loan date cannot be greater than due date");

            foreach (var oldDetail in loanHeader.Loan_Header_Loan_Details)
            {
                var book = await context.Book
                    .FirstOrDefaultAsync(x => x.BookId == oldDetail.BookId);

                if (book != null)
                    book.StockAvailable += 1;
            }

            context.LoanDetail.RemoveRange(loanHeader.Loan_Header_Loan_Details);

            loanHeader.BorrowerName = req.BorrowerName;
            loanHeader.LoanDate = req.LoanDate;
            loanHeader.LoanDueDate = req.LoanDueDate;

            foreach (var detailReq in req.Details)
            {
                var book = await context.Book
                    .FirstOrDefaultAsync(x => x.BookId == detailReq.BookId);

                if (book == null)
                    throw new Exception($"Book not found: {detailReq.BookId}");

                if (book.StockAvailable <= 0)
                    throw new Exception($"Stock not available for book: {book.BookTitle}");

                book.StockAvailable -= 1;

                var newDetail = new LoanDetail
                {
                    LoanHeaderId = loanHeader.LoanHeaderId,
                    BookId = book.BookId
                };

                await repository.AddAsync(newDetail);
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task ReturnLoan(ReqReturnLoanHeader req)
        {
            var header = await iLoanTrObService.GetLoanWithDetails(
                new ReqByIdObj { id = req.LoanHeaderId }
            );

            if (header == null)
                throw new Exception("Loan not found");

            if (header.Status == LoanStatusConstant.Finished)
                throw new Exception("Loan already returned");

            header.ReturnDate = req.ReturnDate;
            header.Status = LoanStatusConstant.Finished;

            if (req.ReturnDate > header.LoanDueDate)
            {
                var lateDays = (req.ReturnDate - header.LoanDueDate).Days;
                header.FineAmount = lateDays * 5000;
            }

            foreach (var detail in header.Loan_Header_Loan_Details)
            {
                var book = await context.Book
                    .FirstOrDefaultAsync(x => x.BookId == detail.BookId);

                if (book != null)
                    book.StockAvailable += 1;
            }

            await context.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<string> GenerateLoanNo()
        {
            try
            {
                const string prefix = "LN";

                var ms = await context.MasterSequences
                    .FirstOrDefaultAsync(x => x.SequenceName == "LOAN");

                int nextSeq;

                if (ms == null)
                {
                    nextSeq = 1;

                    ms = new MasterSequence
                    {
                        SequenceName = "LOAN",
                        MasterSeqNo = 0,
                        SequenceNo = nextSeq,
                        MasterSeqCode = prefix,

                        UsrCrt = "",
                        UsrUpd = "",
                        DtmCrt = DateTime.Now,
                        DtmUpd = DateTime.Now,
                        IntegrityValue = Guid.NewGuid().ToString()
                    };

                    await context.MasterSequences.AddAsync(ms);
                }
                else
                {
                    ms.SequenceNo += 1;
                    nextSeq = ms.SequenceNo;

                    ms.UsrUpd = "";
                    ms.DtmUpd = DateTime.Now;
                }

                await context.SaveChangesAsync();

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
    }
}

