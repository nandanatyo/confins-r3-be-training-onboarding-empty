using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
        private readonly IOfficeBankAccountTrObService iOfficeBankAccountTrObService;

        public RefCurrTrObService(TemplateContext context,
            IOfficeBankAccountTrObService officeBankAccountTrObService, 
            IHttpContextAccessor httpContextAccessor): base(httpContextAccessor)
        {
            this.context = context;
            this.iOfficeBankAccountTrObService = officeBankAccountTrObService;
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

        public async Task<long> GetCurrIdByOfficeBankAccount(ReqByIdObj reqByIdObj)
        {
            OfficeBankAcc off = iOfficeBankAccountTrObService.GetOfficeBankAccEntById(reqByIdObj).Result;
            return off.RefCurrId;
        }
    }
}
