using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Product;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<ResListProductByCategoryID> GetAllProducts()

        {

            ResListProductByCategoryID res = new ResListProductByCategoryID();

            res.ListProductByCategoryIdObj = (from p in context.Product

                                              join c in context.Category on p.CategoryId equals c.CategoryId

                                              select new ProductObj

                                              {

                                                  ProductId = p.ProductId,

                                                  ProductCode = p.ProductCode,

                                                  ProductName = p.ProductName,

                                                  Price = p.Price,

                                                  Stock = p.Stock,

                                                  CategoryId = p.CategoryId,

                                                  CategoryName = c.CategoryName,

                                                  IsParent = c.IsParent,

                                                  ParentId = c.ParentId,

                                              }).ToList();

            return res;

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
