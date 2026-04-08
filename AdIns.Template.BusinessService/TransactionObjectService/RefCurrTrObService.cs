using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.RefBank;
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

        public RefCurrTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<List<DropdownRefCurrObj>> GetRefCurrDropdown()
        {
            //ResListRefCurrObj res = new()
            //{
            //    DropdownRefCurr = await context.RefCurr.Select(x => new DropdownRefCurrObj
            //    {
            //        RefCurrId = x.RefCurrId,
            //        CurrName = x.CurrName
            //    }).ToListAsync()
            //};
            List<DropdownRefCurrObj> res = await context.RefCurr.Select(x => new DropdownRefCurrObj
            {
                RefCurrId = x.RefCurrId,
                CurrName = x.CurrName
            }).ToListAsync();
            return res;
        }

        public async Task<RefCurr> GetRefCurrEntByRefCurrId(ReqByIdObj req)
        {
            RefCurr curr = await context.RefCurr.Where(x => x.RefCurrId == req.Id).FirstOrDefaultAsync();
            return curr;
        }
    }
}
