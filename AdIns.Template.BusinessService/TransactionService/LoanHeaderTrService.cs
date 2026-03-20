using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.LoanDetail;
using AdIns.Template.DTO.Request.LoanHeader;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Office.CustomUI;
using DocumentFormat.OpenXml.Office2010.Excel;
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
        private TemplateContext context;
        private IRepository repository;
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;
        private readonly IBookTrObService iBookTrObService;

        public LoanHeaderTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ILoanHeaderTrObService iLoanHeaderTrObService, IBookTrObService iBookTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]

        public async Task<LoanHeader> AddLoan(ReqLoanHeaderObj req)
        {
            if (req == null || req.LoanDetails == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQ_NOT_FOUND);
            }

            if (req.LoanDate.Date > req.LoanDueDate.Date)
            {
                throw new AdInsCustomException(ExceptionConstant.LOAN_DATE_LTE_LOAN_DUE_DATE);
            }

            LoanHeader newLoanHeader = new LoanHeader()
            {
                LoanNo = await GenerateLoanNo(),
                BorrowerName = req.BorrowerName,
                LoanDate = req.LoanDate,
                Status = req.Status,
                LoanDueDate = req.LoanDueDate,
            };

            List<ReqLoanDetailObj> ListReq = req.LoanDetails;
            var bookIds = ListReq.Select(x => x.BookId).ToList();

            foreach (ReqLoanDetailObj item in ListReq)
            {
                if (item == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
                }

                Book existingBook = iBookTrObService.GetBookById(new ReqByIdObj { Id = item.BookId }).Result;
                if (existingBook == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
                }

                LoanDetail newLoanDetail = new LoanDetail()
                {
                    BookId = item.BookId
                };

                existingBook.StockAvailable -= 1;

                newLoanHeader.LoanDetails.Add(newLoanDetail);
            }

            try
            {
                await repository.AddAsync(newLoanHeader);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return newLoanHeader;
        }

        public async Task<LoanHeader> ReturnLoan(ReqReturnLoanHeaderObj req)
        {
            if (req == null)
            {
                throw new AdInsCustomException(ExceptionConstant.REQ_NOT_FOUND);
            }

            LoanHeader existingLoanHeader = iLoanHeaderTrObService.GetLoanHeaderByNo(new ReqByCodeObj { Code = req.LoanNo }).Result;
            if (existingLoanHeader == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            if (req.ReturnDate.Date < existingLoanHeader.LoanDate.Date)
            {
                throw new AdInsCustomException(ExceptionConstant.RETURN_DATE_GTE_LOAN_DATE);
            }

            var isLate = req.ReturnDate.Date > existingLoanHeader.LoanDueDate.Date;

            int lateDays = isLate
                ? (req.ReturnDate.Date - existingLoanHeader.LoanDueDate.Date).Days
                : 0;

            decimal fineAmount = lateDays * 5000;

            existingLoanHeader.BorrowerName = req.BorrowerName;
            existingLoanHeader.Status = isLate ? "FINISHED" : "RETURNED";
            existingLoanHeader.ReturnDate = req.ReturnDate;
            existingLoanHeader.FineAmount = fineAmount;

            var loanDetails = await context.LoanDetail
                .Where(x => x.LoanHeaderId == existingLoanHeader.LoanHeaderId)
                .ToListAsync();

            var bookIds = loanDetails.Select(x => x.BookId).ToList();
            var books = await context.Book
                .Where(x => bookIds.Contains(x.BookId)).
                ToListAsync();

            foreach (var book in books)
            {
                if (existingLoanHeader.Status == "BORROWED")
                {
                    book.StockAvailable += 1;
                }
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return existingLoanHeader;
        }

        public async Task<LoanHeader> DelLoan(ReqByCodeObj req)
        {
            LoanHeader existingLoanHeader = iLoanHeaderTrObService.GetLoanHeaderByNo(new ReqByCodeObj { Code = req.Code }).Result;
            var loanDetails = await context.LoanDetail
                .Where(x => x.LoanHeaderId == existingLoanHeader.LoanHeaderId)
                .ToListAsync();

            try
            {
                context.RemoveRange(loanDetails);
                repository.Remove(existingLoanHeader);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return existingLoanHeader;
        }

        public async Task<string> GenerateLoanNo()
        {
            string orderPrefix = "LN";

            MasterSequence ms = await context.MasterSequence.Where(x => x.MasterSeqCode == orderPrefix).FirstOrDefaultAsync();

            int nextSequenceNo;
            if (ms == null)
            {
                nextSequenceNo = 1;
                ms = new MasterSequence
                {
                    SequenceName = orderPrefix,
                    SequenceNo = nextSequenceNo,
                    MasterSeqCode = orderPrefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                nextSequenceNo = ms.SequenceNo;
            }

            string orderNo = $"{orderPrefix}{nextSequenceNo:D8}";
            ms.SequenceNo = nextSequenceNo + 1;
            await repository.SaveChangesAsync();
            return orderNo;
        }
    }
}

