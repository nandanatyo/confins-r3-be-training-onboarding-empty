using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Loan;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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
                .Include(x => x.LoanHeader_LoanDetails)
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

                    ListLoanDetail = lh.LoanHeader_LoanDetails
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
