using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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
                .FirstOrDefaultAsync(x => x.ReffAddrCode == code);
        }
    }
}