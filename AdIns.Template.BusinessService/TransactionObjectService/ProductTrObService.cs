using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.DTO.Response.product;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ProductTrObService : BaseService, IProductTrObService
    {
        private readonly TemplateContext context;
        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResProductListObj> GetAllProducts()
        {
            ResProductListObj res = new ResProductListObj();
            res.ListProductObj = (from c in context.Product
                                     select new ResProductObj
                                     {
                                         ProductId = c.ProductId,
                                         ProductName = c.ProductName,
                                         ProductCode = c.ProductCode,
                                         Stock = c.Stock,
                                         Price = c.Price,
                                         CategoryId = c.CategoryId
                                     }).ToList();
            return res;
        }

        public async Task<ResCategoryObj> GetCategoryById(ReqByIdObj req)
        {
            Category category = context.Category.Where(x => x.CategoryId == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            ResCategoryObj res = new ResCategoryObj();
            res.CategoryId = category.CategoryId;
            res.CategoryName = category.CategoryName;
            res.IsParent = category.IsParent;
            res.ParentId = category.ParentId;

            return res;
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x=>x.ProductName == req.name)
                .FirstOrDefaultAsync().Result;
            return product;
        }
    }
}
