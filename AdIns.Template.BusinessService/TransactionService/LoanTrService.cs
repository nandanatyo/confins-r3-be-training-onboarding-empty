using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Journal.DataAccess.Entities;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Request.LoanDetail;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.LoanDetail;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.CodeAnalysis.CSharp.Syntax;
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
        private readonly IBookTrObService iBookTrObService;
        private readonly ILoanTrObService iLoanTrObService;
        public LoanTrService(IBookTrObService iBookTrObService, ILoanTrObService iLoanTrObService,
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.iLoanTrObService = iLoanTrObService;
            this.iBookTrObService = iBookTrObService;
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditLoanHeaderAndLoanDetail(ReqAddEditLoanHeaderAndLoanDetailObj request)
        {
            if (request.ListLoanDetailObj == null || !request.ListLoanDetailObj.Any())
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "ListLoanDetail is NULL"
                });
            }

            if (request.LoanHeaderId == 0)
            {
                //====================ADD LOAN======================


                foreach (ReqLoanDetailObj loanDetailObj in request.ListLoanDetailObj)
                {
                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = loanDetailObj.BookId
                    };
                    ResBookObj existingBook = await iBookTrObService.GetBookByBookId(reqById);
                    if (existingBook == null)
                    {
                        throw new Exception("BOOK ID NOT FOUND");
                    }
                    //VALIDASI STOCK TIDAK BOLEH 0
                    if (existingBook.StockAvailable == 0)
                    {
                        throw new Exception("No Available Stock for this Book ID");
                    }

                    //VALIDASI KETIKA BUKU DIPINJAM, STOCK BERKURANG 1
                    Book book = await context.Books.Where(x => x.BookId == loanDetailObj.BookId).FirstOrDefaultAsync();
                    book.StockAvailable = book.StockAvailable - 1;

                }

                //VALIDASI LOAN DATE TIDAK BOLEH LEBIH DR LOAN DUE DATE
                if (request.LoanDate > request.LoanDueDate)
                {
                    throw new Exception("Loan Date must not be greater than Loan Due Date");
                }

                string loanNo = await GenerateLoanNo();
                LoanHeader newLoanHeader = new LoanHeader()
                {
                    LoanNo = loanNo,
                    BorrowerName = request.BorrowerName,
                    LoanDate = request.LoanDate,
                    LoanDueDate = request.LoanDueDate,
                    //ReturnDate = request.ReturnDate,
                    Status = request.Status
                    //FineAmount = request.FineAmount
                };

                List<ReqLoanDetailObj> listLoanDetailReq = request.ListLoanDetailObj;
                newLoanHeader.LoanDetails = new List<LoanDetail>();
                foreach (ReqLoanDetailObj loanDetailObj in listLoanDetailReq)
                {
                    LoanDetail newLoanDetail = new LoanDetail()
                    {
                        LoanHeaderId = loanDetailObj.LoanHeaderId,
                        BookId = loanDetailObj.BookId
                    };
                    newLoanHeader.LoanDetails.Add(newLoanDetail);
                }
                await repository.AddAsync(newLoanHeader);
            }
            else
            {
                //=======================EDIT LOAN========================

                //VALIDASI HEADER ID HARUS ADA UNTUK EDIT
                LoanHeader existingHeader = await context.LoanHeaders.Where(x => x.LoanHeaderId == request.LoanHeaderId)
                    .Include(x => x.LoanDetails).FirstOrDefaultAsync();

                if (existingHeader == null)
                {
                    throw new Exception("LOAN HEADER NOT FOUND");
                }

                //REMOVE OLD LOAN DETAIL
                List<LoanDetail> oldLoanDetail = await context.LoanDetails.Where(x => x.LoanHeaderId == request.LoanHeaderId).ToListAsync();

                foreach (LoanDetail oldLoan in oldLoanDetail)
                {
                    Book book = await context.Books.Where(x => x.BookId == oldLoan.BookId).FirstOrDefaultAsync();
                    if (book == null)
                    {
                        throw new Exception("Book ID Not found");
                    }
                    book.StockAvailable = book.StockAvailable + 1;
                }
                context.LoanDetails.RemoveRange(oldLoanDetail);

                //VALIDASI BOOK ID HARUS ADA SAAT REQUEST BARU
                foreach (ReqLoanDetailObj loanDetailObj in request.ListLoanDetailObj)
                {
                    ReqByIdObj reqById = new ReqByIdObj()
                    {
                        Id = loanDetailObj.BookId
                    };
                    ResBookObj existingBook = await iBookTrObService.GetBookByBookId(reqById);
                    if (existingBook == null)
                    {
                        throw new Exception("BOOK ID NOT FOUND");
                    }
                    //VALIDASI STOCK TIDAK BOLEH 0
                    if (existingBook.StockAvailable == 0)
                    {
                        throw new Exception("No Available Stock for this Book ID");
                    }

                    //VALIDASI KETIKA BUKU DIPINJAM, STOCK BERKURANG 1
                    Book book = await context.Books.Where(x => x.BookId == loanDetailObj.BookId).FirstOrDefaultAsync();
                    book.StockAvailable = book.StockAvailable - 1;
                }

                //VALIDASI LOAN DATE TIDAK BOLEH LBIH DARI LOAN DUE DATE
                if (request.LoanDate > request.LoanDueDate)
                {
                    throw new Exception("Loan date must not be greater than Loan due date");
                }

                //VALIDASI KETIKA STATUSNYA BERUBAH FINISH, SET RETURN DATE + FINE AMOUNT JIKA ADA, TAMBAH STOK BUKU +1
                if (request.Status == "Finished" && existingHeader.Status != "Finished")
                {
                    DateTime returnDate = request.ReturnDate ?? DateTime.Now;
                    existingHeader.ReturnDate = returnDate;

                    if (returnDate.Date > request.LoanDueDate.Date)
                    {
                        int daysLate = (returnDate.Date - existingHeader.LoanDueDate.Date).Days;

                        existingHeader.FineAmount = daysLate * 5000;
                    }
                    else
                    {
                        existingHeader.FineAmount = 0;
                    }

                    foreach (ReqLoanDetailObj loanDetailObj in request.ListLoanDetailObj)
                    {
                        Book book = await context.Books.Where(x => x.BookId == loanDetailObj.BookId).FirstOrDefaultAsync();
                        if (book == null)
                        {
                            throw new Exception("Book ID Not found");
                        }
                        book.StockAvailable = book.StockAvailable + 1;
                    }
                }

                //ADD HEADER BARU
                existingHeader.BorrowerName = request.BorrowerName;
                existingHeader.Status = request.Status;
                existingHeader.LoanDate = request.LoanDate;
                existingHeader.LoanDueDate = request.LoanDueDate;




                //ADD NEW LOAN DETAIL
                List<ReqLoanDetailObj> listReqNewLoanDetail = request.ListLoanDetailObj;

                foreach (ReqLoanDetailObj newLoan in listReqNewLoanDetail)
                {
                    LoanDetail newLoanDetail = new LoanDetail()
                    {
                        BookId = newLoan.BookId,
                        LoanHeaderId = newLoan.LoanHeaderId
                    };
                    existingHeader.LoanDetails.Add(newLoanDetail);
                }
                
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        public async Task DeleteLoanHeaderAndLoanDetail(ReqByNoObj request)
        {
            LoanHeader loanHeader = await context.LoanHeaders.Where(x => x.LoanNo == request.No).Include(x => x.LoanDetails).FirstOrDefaultAsync();
            if(loanHeader == null)
            {
                throw new Exception("LOAN NO IS NOT FOUND");
            }

            //validasi stok + 1 ketika delete
            foreach(LoanDetail loanDetail in loanHeader.LoanDetails)
            {
                Book book = await context.Books.Where(x => x.BookId == loanDetail.BookId).FirstOrDefaultAsync();
                if(book == null)
                {
                    throw new Exception("BOOK ID IS NOT FOUND");
                }
                book.StockAvailable = book.StockAvailable + 1;
            }

            context.LoanDetails.RemoveRange(loanHeader.LoanDetails);
            context.LoanHeaders.Remove(loanHeader);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }






        public async Task<string> GenerateLoanNo()
        {
            string prefix = "LN";

            MasterSequence ms = await context.MasterSequences
                .Where(x => x.MasterSeqCode == prefix)
                .FirstOrDefaultAsync();

            int currentSeq;

            if (ms == null)
            {
                currentSeq = 1;
                ms = new MasterSequence
                {
                    SequenceName = prefix,
                    SeqNo = currentSeq + 1, // Siapkan untuk order berikutnya
                    MasterSeqCode = prefix
                };
                await context.AddAsync(ms);
            }
            else
            {
                currentSeq = ms.SeqNo;
                ms.SeqNo += 1; // Gunakan += 1 agar tidak terjebak post-increment
            }

            // Menggunakan currentSeq agar OrderNo mulai dari angka saat ini
            string orderNo = $"{prefix}{currentSeq:D8}";

            await repository.SaveChangesAsync(); // Pastikan save changes terpanggil
            return orderNo;
        }
    }
}
