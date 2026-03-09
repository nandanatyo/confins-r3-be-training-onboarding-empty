using AdIns.Core.Service;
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
    public class RefBankTrObService : BaseService , IRefBankTrObService
    {
        private readonly TemplateContext context;
        public RefBankTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAcessor) : base(iHttpContextAcessor)
        {
            this.context = context;
        }

        public async Task<RefBank> GetRefBankByRefBankName(ReqByNameObj req)
        {
            var result = context.RefBank.Where(x => x.BankName == req.Name).FirstOrDefaultAsync().Result;
            return result;
        }

        public async Task<ResListRefBankObj> GetAllRefBankList()
        {
            ResListRefBankObj res = new ResListRefBankObj();
            res.ListProduct = (from b in context.RefBank
                               select new RefBankObj
                               {
                                   RefBankId = b.RefBankId,
                                   BankName = b.BankName,
                                   BankBranch = b.BankBranch,
                               }).AsNoTracking().ToList();
            return res;
        }


    }
}
