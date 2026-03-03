using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ProductTrObService : BaseService, IProductTrObService
    {
        private readonly TemplateContext context;

        public ProductTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Product> GetById(long id)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == id);
        }

        public async Task<Product> GetByCode(string code)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductCode == code);
        }

        public async Task<Product> GetByName(string name)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductName == name);
        }
    }
}
