using AdIns.Core.Service;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Loan;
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
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        private readonly TemplateContext context;
        public LoanTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetLoanById(ReqByIdObj req)
        {
            LoanHeader loan = await context.LoanHeaders.Where(x => x.LoanHeaderId == req.id).FirstOrDefaultAsync();
            return loan;
        }

        public async Task<List<ResLoanHeaderObj>> GetAllLoan()
        {
            var data = await (
                from h in context.LoanHeaders
                join d in context.LoanDetails on h.LoanHeaderId equals d.LoanHeaderId
                join b in context.Books on d.BookId equals b.BookId

                select new
                {
                    h.LoanHeaderId,
                    h.LoanNo,
                    h.BorrowerName,
                    h.LoanDate,
                    h.LoanDueDate,
                    h.ReturnDate,
                    h.Status,
                    h.FineAmount,

                    d.BookId,
                    b.BookTitle
                }
            ).ToListAsync();

            // Grouping biar jadi Header + List Detail
            var result = data
                .GroupBy(x => x.LoanHeaderId)
                .Select(g => new ResLoanHeaderObj
                {
                    LoanHeaderId = g.Key,
                    LoanNo = g.First().LoanNo,
                    BorrowerName = g.First().BorrowerName,
                    LoanDate = g.First().LoanDate,
                    LoanDueDate = g.First().LoanDueDate,
                    ReturnDate = g.First().ReturnDate,
                    Status = g.First().Status,
                    FineAmount = g.First().FineAmount,

                    Details = g.Select(d => new ResLoanDetailObj
                    {
                        BookId = d.BookId,
                        BookTitle = d.BookTitle
                    }).ToList()
                })
                .ToList();

            return result;
        }
    }
}
