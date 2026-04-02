using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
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
        public RefBankTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefBankObj> GetAllRefBankObj()
        {
            ResListRefBankObj res = new ResListRefBankObj();
            res.ListRefBank = await (from b in context.RefBank
                                     select new ResRefBankObj
                                     {
                                         RefBankId = b.RefBankId,
                                         BankName = b.BankName,
                                     }).ToListAsync();
            return res;
        }
    }
}
