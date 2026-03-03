using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ProductTrObService : BaseService, IProductTrObService
    {
        private readonly TemplateContext context;

        public ProductTrObService(
            TemplateContext context,
            IHttpContextAccessor ihttpContextAccessor
        ) : base(ihttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Product> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = context.Product
                .Where(x => x.ProductCode == req.Code)
                .FirstOrDefaultAsync().Result;
            return product;
        }

    }
}