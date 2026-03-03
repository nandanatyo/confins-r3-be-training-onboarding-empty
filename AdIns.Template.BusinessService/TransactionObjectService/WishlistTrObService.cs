using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class WishlistTrObService : BaseService, IWishlistTrObService
    {
        private readonly TemplateContext context;

        public WishlistTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<List<Wishlist>> GetByCustId(long custId)
        {
            return await context.Wishlists
                .Where(x => x.CustId == custId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}