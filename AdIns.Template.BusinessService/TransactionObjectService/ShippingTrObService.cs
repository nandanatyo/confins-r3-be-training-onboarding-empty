using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ShippingTrObService : BaseService, IShippingTrObService
    {
        private readonly TemplateContext context;

        public ShippingTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Shipping> GetById(long id)
        {
            return await context.Shippings
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ShippingId == id);
        }
    }
}