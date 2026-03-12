using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        private readonly ICategoryTrObService category;
        public ProductTrObService(TemplateContext context,  ICategoryTrObService category,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.category = category;
        }

        public async Task<List<ResProductObj>> GetListProductByCategoryId(ReqByIdObj request)
        {
            var products = await context.Product
                .Include(x => x.Categories)
                .Where(x => x.CategoryId == request.Id)
                .AsNoTracking()
                .ToListAsync();

            if (products == null)
            {
                return null;
            }

            var res = products.Select(product => new ResProductObj
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                Stock = product.Stock,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Categories.CategoryName
            }).ToList();

            return res;
        }

        public async Task<ResProductObj> GetProductByCode(ReqByCodeObj request)
        {
            Product product = context.Product.Where(x => x.ProductCode == request.Code)
                .Include(x => x.Categories)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            //Category category = context.Category.Where(x => x.CategoryId == product.CategoryId)
            //    .AsNoTracking().FirstOrDefaultAsync().Result;

            //ResCategoryObj categoryName = await category.GetCategoryById(new ReqByIdObj() { Id = product.CategoryId });
            if (product == null)
            {
                return null;
            }

            ResProductObj res = new ResProductObj()
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                CategoryName = product.Categories?.CategoryName
            };

            return res;
        }

        public async Task<ResProductObj> GetProductById(ReqByIdObj request)
        {
            Product product = context.Product.Where(x => x.ProductId == request.Id)
                .Include(x => x.Categories)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            //Category category = context.Category.Where(x => x.CategoryId == product.CategoryId)
            //    .AsNoTracking().FirstOrDefaultAsync().Result;

            if(product == null)
            {
                return null;
            }

            //ResCategoryObj categoryName = await category.GetCategoryById(new ReqByIdObj() { Id = product.CategoryId });

            ResProductObj res = new ResProductObj()
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductCode = product.ProductCode,
                Price = product.Price,
                Stock = product.Stock,
                CategoryId = product.CategoryId,
                CategoryName = product.Categories.CategoryName,
            };

            return res;
        }

        public async Task<Product> GetProductByIdNoTracking(ReqByIdObj request)
        {
            Product product = await context.Product.Where(x => x.ProductId == request.Id)
            .Include(x => x.Categories).FirstOrDefaultAsync();

            if(product == null)
            {
                return null;
            }

            return product;
        }

        public async Task<Product> GetProductByName(ReqByNameObj request)
        {
            Product product = context.Product.Where(x => x.ProductName == request.Name)
                .FirstOrDefaultAsync().Result;

            return product;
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
    }
}
