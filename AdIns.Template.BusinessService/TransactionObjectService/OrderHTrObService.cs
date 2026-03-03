using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class OrderHTrObService : BaseService, IOrderHTrObService
    {
        private readonly TemplateContext context;

        public OrderHTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<OrderH> GetById(long orderHId)
        {
            return await context.OrderHs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderHId == orderHId);
        }

        public async Task<OrderH> GetByIdWithDetails(long orderHId)
        {
            return await context.OrderHs
                .Include(x => x.OrderDs)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OrderHId == orderHId);
        }

        public async Task<List<OrderH>> GetByCustId(long custId)
        {
            return await context.OrderHs
                .Where(x => x.CustId == custId)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
