using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.LoanDetail;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListLoanDetailObj> GetLoanDetailsByLoanNo(ReqByNameObj req)
        {
            ResListLoanDetailObj res = new ResListLoanDetailObj();

            var query = await (from lh in context.LoanHeader
                               where lh.LoanNo == req.Name
                               select new
                               {
                                   LoanH = lh
                               }).AsNoTracking().FirstOrDefaultAsync();

            if (query == null)
            {
                throw new Exception("Loan not found");
            }

            res.LoanHeaderId = query.LoanH.LoanHeaderId;
            res.LoanNo = query.LoanH.LoanNo;
            res.LoanDate = query.LoanH.LoanDate;
            res.LoanDueDate = query.LoanH.LoanDueDate;
            res.Status = query.LoanH.Status;
            res.FineAmount = query.LoanH.FineAmount;

            res.ListLoanDetailObj = await (from ld in context.LoanDetail
                                           join lh in context.LoanHeader on ld.LoanHeaderId equals lh.LoanHeaderId
                                           join b in context.Book on ld.BookId equals b.BookId
                                           where lh.LoanNo == req.Name
                                           select new ResLoanDetailObj
                                           {
                                               LoanDetailId = ld.LoanDetailId,
                                               LoanHeaderId = ld.LoanHeaderId,
                                               BookId = ld.BookId,
                                               BookTitle = b.BookTitle,
                                               BookAuthorName = b.BookAuthorName
                                           }).ToListAsync();

            return res;
        }
    }
}