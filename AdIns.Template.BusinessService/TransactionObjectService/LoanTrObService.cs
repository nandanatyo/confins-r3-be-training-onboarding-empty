using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetById(long id)
        {
            return await context.LoanHeaders
                .FirstOrDefaultAsync(x => x.LoanHeaderId == id);
        }

        public async Task<ResLoanByLoanNoObj> GetByLoanNo(string loanId)
        {
            var data = await context.LoanHeaders
                .Where(h => h.LoanNo == loanId)
                .Select(h => new ResLoanByLoanNoObj
                {
                    LoanHeaderId = h.LoanHeaderId,
                    LoanNo = h.LoanNo,
                    BorrowerName = h.BorrowerName,
                    LoanDate = h.LoanDate,
                    LoanDueDate = h.LoanDueDate,
                    Status = h.Status,

                    Books = h.LoanDetails.Select(d => new ResLoanDetailBookObj
                    {
                        BookId = d.Book.BookId,
                        BookTitle = d.Book.BookTitle,
                        BookAuthor = d.Book.BookAuthor
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (data == null)
                throw new AdInsCustomException("LOAN_NOT_FOUND");

            return data;
        }
    }
}