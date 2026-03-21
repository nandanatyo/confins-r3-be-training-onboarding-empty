using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class LoanHeaderTrObService : BaseService, ILoanHeaderTrObService
    {
        private readonly TemplateContext context;

        public LoanHeaderTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetLoanHeaderByLoanNo(ReqByNoObj req)
        {
            LoanHeader loanHeader = await context.LoanHeader
                .Include(x => x.LoanDetails)
                .Where(x => x.LoanNo == req.No)
                .FirstOrDefaultAsync();

            return loanHeader;
        }

        public async Task<ResListLoanHeaderObj> GetAllLoanHeader()
        {
            ResListLoanHeaderObj res = new ResListLoanHeaderObj();

            res.ListLoanHeader = await context.LoanHeader
                .Select(lh => new ResLoanHeaderObj
                {
                    LoanHeaderId = lh.LoanHeaderId,
                    LoanNo = lh.LoanNo,
                    BorrowerName = lh.BorrowerName,
                    LoanDate = lh.LoanDate,
                    LoanDueDate = lh.LoanDueDate,
                    ReturnDate = lh.ReturnDate,
                    Status = lh.Status,
                    FineAmount = lh.FineAmount,

                    ListLoanDetail = lh.LoanDetails
                        .Select(ld => new ResLoanDetailObj
                        {
                            LoanDetailId = ld.LoanDetailId,
                            LoanHeaderId = ld.LoanHeaderId,
                            BookId = ld.BookId
                        }).ToList()
                })
                .ToListAsync();

            return res;
        }
    }
}
