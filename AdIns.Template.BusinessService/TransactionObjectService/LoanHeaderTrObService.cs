using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.LoanHeader;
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

        public LoanHeaderTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetLoanHeaderById(ReqByIdObj req)
        {
            LoanHeader loanHeader = context.LoanHeader.Where(x => x.LoanHeaderId == req.Id).FirstOrDefaultAsync().Result;
            return loanHeader;
        }

        public async Task<LoanHeader> GetLoanHeaderByNo(ReqByCodeObj req)
        {
            LoanHeader loanHeader = context.LoanHeader.Where(x => x.LoanNo == req.Code).FirstOrDefaultAsync().Result;
            return loanHeader;
        }

        public async Task<ResLoanHeaderObj> GetDetailLoanHeaderByNo(ReqByCodeObj req)
        {
            ResLoanHeaderObj res = await (from l in context.LoanHeader
                                          where l.LoanNo == req.Code
                                          select new ResLoanHeaderObj
                                          {
                                              LoanHeaderId = l.LoanHeaderId,
                                              LoanNo = l.LoanNo,
                                              BorrowerName = l.BorrowerName,
                                              LoanDate = l.LoanDate,
                                              LoanDueDate = l.LoanDueDate,
                                              ReturnDate = l.ReturnDate,
                                              Status = l.Status,
                                              FineAmount = l.FineAmount
                                          }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }
    }
}
