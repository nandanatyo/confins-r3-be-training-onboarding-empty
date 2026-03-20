using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.LoanDetail;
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
    public class LoanDetailTrObService : BaseService, ILoanDetailTrObService
    {
        private readonly TemplateContext context;

        public LoanDetailTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResLoanDetailListObj> GetLoanDetailByLHNo(ReqByCodeObj req)
        {
            ResLoanDetailListObj res = new ResLoanDetailListObj();
            res.LoanDetails = await (from lh in context.LoanHeader
                                     join ld in context.LoanDetail
                                     on lh.LoanHeaderId equals ld.LoanHeaderId
                                     join b in context.Book
                                     on ld.BookId equals b.BookId
                                     where lh.LoanNo == req.Code
                                     select new ResLoanDetailObj
                                     {
                                         LoanHeaderId = lh.LoanHeaderId,
                                         LoanDetailId = ld.LoanDetailId,
                                         BookId = b.BookId,
                                         BookTitle = b.BookTitle,
                                         BookAuthorName = b.BookAuthorName,
                                         BookPublisher = b.BookPublisher,
                                         BookCategory = b.BookCategory
                                     }).AsNoTracking().ToListAsync();

            return res;
        }
    }
}
