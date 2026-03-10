using AdIns.Core.Service;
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

        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResProductObj> GetProductById(ReqByIdObj req)
        {

            var product = await context.Product.Where(x => x.ProductId == req.id).AsNoTracking().FirstOrDefaultAsync();

            return new ResProductObj
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                Stock = product.Stock,
                Price = product.Price,
            };
        }

        public async Task<ResProductListObj> GetProductGridById(ReqByIdObj req)
        {
            var products = await context.Product
                .Where(x => x.ProductId == req.id)
                .AsNoTracking()
                .Select(x => new ResProductObj
                {
                    ProductId = x.ProductId,
                    ProductCode = x.ProductCode,
                    ProductName = x.ProductName,
                    Stock = x.Stock,
                    Price = x.Price
                })
                .ToListAsync();

            return new ResProductListObj
            {
                ListProductsObj = products
            };
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x => x.ProductName == req.name).FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<Product> GetProductByCode(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.code).FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<ResProductObj> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.code).FirstOrDefaultAsync().Result;

            if (product == null)
            {
                return null;
            }

            ResProductObj response = new ResProductObj
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Price = product.Price,
                Stock = product.Stock,
            };

            return response;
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

        public async Task<ResProductListObj> GetProductsByCategoryId(ReqByIdObj req)
        {
            var list = await context.Product
                .Where(p => p.CategoryId == req.id)
                .Select(p => new ResProductObj
                {
                    ProductId = p.ProductId,
                    ProductCode = p.ProductCode,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync();

            return new ResProductListObj
            {
                ListProductsObj = list
            };
        }
    }
}
