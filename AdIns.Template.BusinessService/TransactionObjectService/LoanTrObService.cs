using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.LoanDetail;
using AdIns.Template.DTO.Res.LoanHeader;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class LoanTrObService : ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(TemplateContext context)
        {
            this.context = context;
        }

        public async Task<ResListLoanHeader> GetAllLoan()
        {
            var loans = await context.LoanHeader
                .Include(x => x.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .ToListAsync();

            return new ResListLoanHeader
            {
                ListLoanObj = loans.Select(x => new ResLoanHeader
                {
                    LoanHeaderId = x.LoanHeaderId,
                    LoanNo = x.LoanNo,
                    BorrowerName = x.BorrowerName,
                    LoanDate = x.LoanDate,
                    LoanDueDate = x.LoanDueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.Status,
                    FineAmount = x.FineAmount,

                    Details = x.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                    {
                        BookId = d.BookId,
                        BookTitle = d.Loan_Detail_Book.BookTitle,
                        BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                    }).ToList()
                }).ToList()
            };
        }

        public async Task<ResListLoanBookInfo> GetBooksByIds(List<long> bookIds)
        {
            var books = await context.Book
                .Where(x => bookIds.Contains(x.BookId))
                .Select(x => new ResLoanBookInfo
                {
                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    StockAvailable = x.StockAvailable
                })
                .ToListAsync();

            return new ResListLoanBookInfo
            {
                ListLoanBookInfo = books
            };
        }

        public async Task<ResLoanHeader> GetLoanById(ReqByIdObj req)
        {
            var x = await context.LoanHeader
                .Include(h => h.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.id);

            if (x == null)
                throw new Exception("Loan not found");

            return new ResLoanHeader
            {
                LoanHeaderId = x.LoanHeaderId,
                LoanNo = x.LoanNo,
                BorrowerName = x.BorrowerName,
                LoanDate = x.LoanDate,
                LoanDueDate = x.LoanDueDate,
                ReturnDate = x.ReturnDate,
                Status = x.Status,
                FineAmount = x.FineAmount,

                Details = x.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                {
                    BookId = d.BookId,
                    BookTitle = d.Loan_Detail_Book.BookTitle,
                    BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                }).ToList()
            };
        }

        public async Task<LoanHeader> GetLoanByIdEntity(ReqByIdObj req)
        {
            return await context.LoanHeader
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.id);
        }

        public async Task<ResLoanHeader> GetLoanByNo(ReqByCodeObj request)
        {
            var x = await context.LoanHeader
                .Include(h => h.Loan_Header_Loan_Details)
                .ThenInclude(d => d.Loan_Detail_Book)
                .FirstOrDefaultAsync(x => x.LoanNo == request.code);

            if (x == null)
                throw new Exception("Loan not found");

            return new ResLoanHeader
            {
                LoanHeaderId = x.LoanHeaderId,
                LoanNo = x.LoanNo,
                BorrowerName = x.BorrowerName,
                LoanDate = x.LoanDate,
                LoanDueDate = x.LoanDueDate,
                ReturnDate = x.ReturnDate,
                Status = x.Status,
                FineAmount = x.FineAmount,

                Details = x.Loan_Header_Loan_Details.Select(d => new ResLoanDetail
                {
                    BookId = d.BookId,
                    BookTitle = d.Loan_Detail_Book.BookTitle,
                    BookAuthorName = d.Loan_Detail_Book.BookAuthorName
                }).ToList()
            };
        }

        public async Task<LoanHeader> GetLoanWithDetails(ReqByIdObj req)
        {
            return await context.LoanHeader
                .Include(x => x.Loan_Header_Loan_Details)
                .FirstOrDefaultAsync(x => x.LoanHeaderId == req.id);
        }
    }
}
