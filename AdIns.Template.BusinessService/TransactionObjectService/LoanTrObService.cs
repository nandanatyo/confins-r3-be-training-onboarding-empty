using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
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

        public LoanTrObService(TemplateContext context,
            IHttpContextAccessor accessor) : base(accessor)
        {
            this.context = context;
        }

        public async Task<ResLoanObj> GetLoanById(ReqByIdObj req)
        {
            var data = await (from h in context.LoanHeader
                              where h.LoanHeaderId == req.id
                              select new ResLoanObj
                              {
                                  LoanHeaderId = h.LoanHeaderId,
                                  LoanNo = h.LoanNo,
                                  BorrowerName = h.BorrowerName,
                                  LoanDate = h.LoanDate,
                                  LoanDueDate = h.LoanDueDate,
                                  ReturnDate = h.ReturnDate,
                                  Status = h.Status,
                                  FineAmount = h.FineAmount
                              }).FirstOrDefaultAsync();

            data.LoanDetails = await (from d in context.LoanDetail
                                      join b in context.Book on d.BookId equals b.BookId
                                      where d.LoanHeaderId == req.id
                                      select new ResLoanDetailObj
                                      {
                                          BookId = b.BookId,
                                          BookTitle = b.BookTitle
                                      }).ToListAsync();

            return data;
        }
        public async Task<ResListLoanObj> GetAllLoan()
        {
            ResListLoanObj res = new ResListLoanObj();

            res.ListLoan = await context.LoanHeader
                .Select(h => new ResLoanObj
                {
                    LoanHeaderId = h.LoanHeaderId,
                    LoanNo = h.LoanNo,
                    BorrowerName = h.BorrowerName,
                    LoanDate = h.LoanDate,
                    LoanDueDate = h.LoanDueDate,
                    ReturnDate = h.ReturnDate,
                    Status = h.Status,
                    FineAmount = h.FineAmount
                }).ToListAsync();

            return res;
        }
    }
}
