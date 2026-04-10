using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefBank;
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
    public class RefBankTrObService : BaseService, IRefBankTrObService
    {
        private readonly TemplateContext context;

        public RefBankTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResListRefBankObj> GetAllRefBankList()
        {
            ResListRefBankObj res = new ResListRefBankObj();
            res.ListRefBank = (from r in context.RefBank
                               select new RefBankObj
                               {
                                   RefBankId = r.RefBankId,
                                   BankName = r.BankName,
                                   BankBranch = r.BankBranch,
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<RefBank> GetRefBankByRefBankId(ReqByIdObj req)
        {
            var result = context.RefBank.Where(x => x.RefBankId == req.id)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.BANK_ID_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }
    }
}
