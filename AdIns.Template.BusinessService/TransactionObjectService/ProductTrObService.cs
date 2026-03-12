using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResProductObj> GetProductByProductId(ReqByIdObj req)
        {
            Product product = context.Product.Where(x => x.ProductId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            ResProductObj res = new ResProductObj();
            res.ProductId = product.ProductId;
            res.ProductCode = product.ProductCode;
            res.ProductName = product.ProductName;
            res.stock = product.Stock;
            res.price = product.Price;
            res.CategoryId = product.CategoryId;
            return res;
        }

        public async Task<Product> GetProductByProductName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x => x.ProductName == req.Name).FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<Product> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.Code).FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<ResListProduct> GetAllProducts()
        {
            ResListProduct res = new ResListProduct();

            res.ListProduct = (from c in context.Product
                                  join t in context.Category on
                                  c.CategoryId equals t.CategoryId


                                  select new ResProductObj
                                  {
                                      ProductId = c.ProductId,
                                      ProductCode = c.ProductCode,
                                      ProductName = c.ProductName,
                                      stock = c.Stock,
                                      price = c.Price,
                                      CategoryId = c.CategoryId,
                                      CategoryName = t.CategoryName,
                                      IsParent = t.IsParent,
                                      ParentId = t.ParentId

                                  }).ToList();

            return res;
        }
    }
}