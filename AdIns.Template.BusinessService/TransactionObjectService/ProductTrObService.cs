using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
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
        public ProductTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor)
            : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<Product> GetProductById(ReqByIdObj req)
        {
            Product product = context.Product
                .Where(x => x.ProductId == req.Id)
                .FirstOrDefaultAsync().Result;
            return product != null ? product : null;
        }

        public async Task<Product> GetProductByCode(ReqByCodeObj req)
        {
            Product product = context.Product
                .Where(x => x.ProductCode == req.Code)
                .FirstOrDefaultAsync().Result;
            return product != null ? product : null;
        }

        public async Task<ResProductListObj> GetListProductByCategoryId(ReqByIdObj req)
        {
            ResProductListObj res = new()
            {
                ListResProductObj = await (from p in context.Product
                                     join c in context.Category on p.CategoryId equals c.CategoryId
                                     where p.CategoryId == req.Id
                                     select new ResProductObj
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
                                     }).AsNoTracking().ToListAsync()
            };
            return res;
        }

        public async Task<ResProductListObj> GetAllProduct()
        {
            ResProductListObj res = new()
            {
                ListResProductObj = await (from p in context.Product
                                     join c in context.Category on p.CategoryId equals c.CategoryId
                                     select new ResProductObj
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
                                     }).AsNoTracking().ToListAsync()
            };
            return res;
        }

        public async Task<ResProductObj> GetProductByCodeMapped(ReqByCodeObj req)
        {
            ResProductObj res = await (from p in context.Product
                                   join c in context.Category on p.CategoryId equals c.CategoryId
                                   where p.ProductCode == req.Code
                                   select new ResProductObj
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
                                   }).AsNoTracking().FirstOrDefaultAsync();
            return res;
        }
    }
}
