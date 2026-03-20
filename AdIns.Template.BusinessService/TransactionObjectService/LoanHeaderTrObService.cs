using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Book;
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
    public class LoanHeaderTrObService : BaseService, ILoanHeaderTrObService
    {
        private readonly TemplateContext context;
        public LoanHeaderTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<LoanDetail>> GetListLoanDetailByLoanHeaderId(ReqByIdObj req)
        {
            List<LoanDetail> res = await context.LoanDetail.Where(x => x.LoanHeaderId == req.Id).ToListAsync();
            return res;
        }

        public async Task<ResLoanHeaderWithBooksObj> GetLoanDataByLoanNo(ReqByStringObj req)
        {
            ResLoanHeaderWithBooksObj res = await (from lh in context.LoanHeader join ld in context.LoanDetail
                                      on lh.LoanHeaderId equals ld.LoanHeaderId into ldGroup where lh.LoanNo == req.Str
                                      select new ResLoanHeaderWithBooksObj
                                      {
                                          LoanNo = lh.LoanNo,
                                          BorrowerName = lh.BorrowerName,
                                          Status = lh.Status,
                                          LoanDate = lh.LoanDate,
                                          LoanDueDate = lh.LoanDueDate,
                                          ReturnDate = lh.ReturnDate,
                                          LoanedBooks = (from ld in ldGroup join b in context.Book
                                                         on ld.BookId equals b.BookId
                                                         select new ResBookObj
                                                         {
                                                             BookId = b.BookId,
                                                             BookTitle = b.BookTitle,
                                                             BookAuthorName = b.BookAuthorName,
                                                             BookCategory = b.BookCategory,
                                                             BookPublisher = b.BookPublisher,
                                                             PublishDate = b.PublishDate,
                                                             StockAvailable = b.StockAvailable,
                                                         }).ToList(),
                                      }).AsNoTracking().FirstOrDefaultAsync();
            return res;
        }

        public async Task<LoanHeader> GetLoanHeaderEntByLoanNo(ReqByStringObj req)
        {
            LoanHeader lh = await context.LoanHeader.Where(x => x.LoanNo == req.Str).FirstOrDefaultAsync();
            return lh;
        }

        public async Task<ResLoanHeaderObj> GetLoanHeaderObjByLoanNo(ReqByStringObj req)
        {
            ResLoanHeaderObj res = await context.LoanHeader.Where(x => x.LoanNo == req.Str).AsNoTracking()
                .Select(x => new ResLoanHeaderObj
                {
                    LoanHeaderId = x.LoanHeaderId,
                    LoanNo = x.LoanNo,
                    BorrowerName = x.BorrowerName,
                    LoanDate = x.LoanDate,
                    LoanDueDate = x.LoanDueDate,
                    ReturnDate = x.ReturnDate,
                    Status = x.Status,
                    FineAmount = x.FineAmount,
                }).FirstOrDefaultAsync();
            return res;
        }
    }
}
