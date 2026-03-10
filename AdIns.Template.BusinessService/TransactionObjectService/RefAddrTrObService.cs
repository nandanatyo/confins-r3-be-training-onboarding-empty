using AdIns.Core.Service;
using AdIns.DataModel.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefAddrTrObService : BaseService, IRefAddrTrObService
    {
        private readonly TemplateContext context;

        public RefAddrTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor
        ) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<RefAddr> GetByCode(string code)
        {
            return await context.RefAddr
                .FirstOrDefaultAsync(x => x.RefAddrCode == code);
        }

        public async Task<List<KeyValueObj>> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> res = new List<KeyValueObj>();

            res = (from r in context.RefAddr
                   select new KeyValueObj
                   {
                       Key = r.RefAddrId,
                       Value = r.RefAddrName,
                   }).ToList();

            return res;
        }

    }
}