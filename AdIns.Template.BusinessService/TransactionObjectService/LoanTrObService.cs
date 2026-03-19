using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class LoanTrObService : BaseService, ILoanTrObService
    {
        private readonly TemplateContext context;

        public LoanTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<LoanHeader> GetById(long id)
        {
            return await context.LoanHeaders
                .FirstOrDefaultAsync(x => x.LoanHeaderId == id);
        }
    }
}