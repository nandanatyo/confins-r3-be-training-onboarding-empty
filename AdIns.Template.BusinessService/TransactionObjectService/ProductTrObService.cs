using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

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

        public async Task<ProductObj> GetProductById(ReqByIdObj req)
        {
            ProductObj product = await (from p in context.Product
                                        where p.ProductId == req.Id
                                        select new ProductObj
                                        {
                                            ProductId = p.ProductId,
                                            ProductCode = p.ProductCode,
                                            ProductName = p.ProductName,
                                            Price = p.Price,
                                            Stock = p.Stock,
                                            CategoryId = p.CategoryId
                                        }).FirstOrDefaultAsync();

            return product;
        }

        public async Task<ProductObj> GetProductByProductCode(ReqByCodeObj reqProductByCode)
        {
            ProductObj product = await (from p in context.Product
                                        where p.ProductCode == reqProductByCode.Code
                                        select new ProductObj
                                        {
                                            ProductId = p.ProductId,
                                            ProductCode = p.ProductCode,
                                            ProductName = p.ProductName,
                                            Price = p.Price,
                                            Stock = p.Stock,
                                            CategoryId = p.CategoryId
                                        }).FirstOrDefaultAsync();

            return product;
        }

        public async Task<Product> GetProductByCode(ReqAddProductObj req)
        {
            Product product = await context.Product
                .FirstOrDefaultAsync(x => x.ProductCode == req.ProductCode);

            return product;
        }

    }
}