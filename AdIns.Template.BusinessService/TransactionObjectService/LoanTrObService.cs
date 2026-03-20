using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Loan;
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
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResLoanHeaderAndLoanDetailObj> GetLoanHeaderAndLoanDetailByNo(ReqByNoObj request)
        {
            ResLoanHeaderAndLoanDetailObj res = await (
                from lh in context.LoanHeaders
                where lh.LoanNo == request.No
                select new ResLoanHeaderAndLoanDetailObj
                {
                    LoanHeaderId = lh.LoanHeaderId,
                    LoanNo = lh.LoanNo,
                    BorrowerName = lh.BorrowerName,
                    LoanDate = lh.LoanDate,
                    LoanDueDate = lh.LoanDueDate,
                    ReturnDate = lh.ReturnDate,
                    Status = lh.Status,
                    FineAmount = lh.FineAmount,
                    ResListLoanDetailObj = (
                        from ld in context.LoanDetails
                        where ld.LoanHeaderId == lh.LoanHeaderId
                        select new ResLoanDetailObj
                        {
                            LoanDetailId = ld.LoanDetailId,
                            LoanHeaderId = ld.LoanHeaderId,
                            BookId = ld.BookId
                        }).ToList()
                }).FirstOrDefaultAsync();

            return res;
        }
    }
}
