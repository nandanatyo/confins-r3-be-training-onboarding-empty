using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.RefCurr;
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
    public class RefCurrTrObService : BaseService, IRefCurrTrObService
    {
        private readonly TemplateContext context;

        public RefCurrTrObService(TemplateContext context, IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListRefCurrObj> GetAllRefCurrObj()
        {
            ResListRefCurrObj res = new ResListRefCurrObj();
            res.ListRefCurr = await (from c in context.RefCurr
                                     where c.IsActive == 'Y'
                                     select new ResRefCurrObj
                                     {
                                         RefCurrId = c.RefCurrId,
                                         CurrName = c.CurrName,
                                     }).ToListAsync();
            return res;
        }
    }
}
