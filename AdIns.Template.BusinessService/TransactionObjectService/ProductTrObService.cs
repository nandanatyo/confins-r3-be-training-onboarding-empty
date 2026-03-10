using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.product;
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
    public class ProductTrObService : BaseService, IProductTrObService
    {
        private readonly TemplateContext context;


        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAcessor) : base(iHttpContextAcessor)
        {
            this.context = context;
        }

        public async Task<Product> GetProductByProductCode(string ProductCode)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductCode == ProductCode);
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

        public async Task<Product> GetProductByProductId(long ProductId)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == ProductId);
        }

        public async Task<Product> GetProductByProductName(string ProductName)
        {
            return await context.Product
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductName == ProductName);
        }


    }
}
