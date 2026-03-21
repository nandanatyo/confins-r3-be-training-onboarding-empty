using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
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

        // ===================== GET ALL =====================
        public async Task<ResLoanListObj> GetAll()
        {
            // 1. Ambil data list-nya terlebih dahulu
            List<ResLoanObj> loanData = await context.LOAN_HEADER
                .AsNoTracking()
                .Include(x => x.LoanHeader_LoanDetails)
                .ThenInclude(d => d.LoanDetail_Book)
                .Select(x => new ResLoanObj
                {
                    loan_header_id = x.LoanHeaderId,
                    loan_no = x.LoanNo,
                    borrower_name = x.BorrowerName,
                    loan_date = x.LoanDate,
                    loan_due_date = x.LoanDueDate,
                    return_date = x.ReturnDate,
                    status = x.Status,
                    fine_amount = x.FineAmount,

                    // Mapping Detail List
                    details = x.LoanHeader_LoanDetails.Select(d => new ResLoanDetailObj
                    {
                        book_id = d.BookId,
                        book_title = d.LoanDetail_Book.BookTitle
                    }).ToList()
                })
                .ToListAsync();

            return new ResLoanListObj
            {
                ResLoanList = loanData
            };
        }

        // ===================== GET BY LOAN NO =====================
        public async Task<ResLoanObj> GetByLoanNo(ReqByNoObj req)
        {
            var data = await context.LOAN_HEADER
                .Include(x => x.LoanHeader_LoanDetails)
                .ThenInclude(d => d.LoanDetail_Book)
                .Where(x => x.LoanNo == req.no)
                .Select(x => new ResLoanObj
                {
                    loan_header_id = x.LoanHeaderId,
                    loan_no = x.LoanNo,
                    borrower_name = x.BorrowerName,
                    loan_date = x.LoanDate,
                    loan_due_date = x.LoanDueDate,
                    return_date = x.ReturnDate,
                    status = x.Status,
                    fine_amount = x.FineAmount,

                    details = x.LoanHeader_LoanDetails.Select(d => new ResLoanDetailObj
                    {
                        book_id = d.BookId,
                        book_title = d.LoanDetail_Book.BookTitle
                    }).ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (data == null)
                throw new Exception("Loan tidak ditemukan");

            return data;
        }

        // ===================== GET ENTITY (BUAT SERVICE) =====================
        public async Task<LoanHeader> GetByLoanNoEntity(string loanNo)
        {
            return await context.LOAN_HEADER
                .Include(x => x.LoanHeader_LoanDetails)
                .FirstOrDefaultAsync(x => x.LoanNo == loanNo);
        }

        // ===================== GENERATE LOAN NO =====================
        public async Task<string> GenerateLoanNo()
        {
            int count = await context.LOAN_HEADER.CountAsync();
            return $"LN{(count + 1).ToString("D8")}";
        }
    }
}