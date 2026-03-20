using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.book;
using AdIns.Template.DTO.Response.loan;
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
        public LoanTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetLoanHeaderByLoanHeaderId(ReqByIdObj req)
        {
            LoanHeader loanHeader = context.LoanHeader.Where(x => x.LoanHeaderId == req.id)
                .FirstOrDefaultAsync().Result;
            return loanHeader;
        }

        public async Task<ResLoanHeaderObj> GetLoanDataByLoanHeaderId (ReqByIdObj req)
        {
            ResLoanHeaderObj res = await (from lh in context.LoanHeader
                                          join ld in context.LoanDetail on lh.LoanHeaderId equals ld.LoanHeaderId
                                          where lh.LoanHeaderId == req.id
                                          select new ResLoanHeaderObj
                                          {
                                              LoanHeaderId = lh.LoanHeaderId,
                                              LoanNo = lh.LoanNo,
                                              BorrowerName = lh.BorrowerName,
                                              LoanDate = lh.LoanDate,
                                              LoanDueDate = lh.LoanDueDate,
                                              ReturnDate = (DateTime)lh.ReturnDate,
                                              Status = lh.Status,
                                              FineAmt = (int)lh.FineAmt
                                          }).FirstOrDefaultAsync();

            res.ListLoanDetail = await (from ld in context.LoanDetail
                                        join b in context.Book on ld.BookId equals b.BookId
                                        where ld.LoanHeaderId == req.id
                                        select new ResLoanDetailObj
                                        {
                                            LoanDetailId = ld.LoanDetailId,
                                            LoanHeaderId = ld.LoanHeaderId,
                                            BookId = ld.BookId
                                        }).ToListAsync();
            return res;
        }
    }
}
