using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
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

        public async Task<ResProductObj> GetProductById(ReqByIdObj req)
        {
            Product product = context.Products.Where(x => x.ProductID == req.id).AsNoTracking().FirstOrDefaultAsync().Result;

            ResProductObj res = new ResProductObj();
            res.ProductID = product.ProductID;
            res.ProductCode = product.ProductCode;
            res.ProductName = product.ProductName;
            res.Stock = product.Stock;
            res.Price = product.Price;
            res.CategoryId = product.CategoryId;
            return res;
        }

        public async Task<Product> GetProductByIdEnt(ReqByIdObj req)
        {
            Product product = context.Products.Where(x => x.ProductID == req.id).FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Products.Where(x => x.ProductName == req.name).FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<Product> GetProductByCode(ReqByCodeObj req)
        {
            Product product = context.Products.Where(x => x.ProductCode == req.orderNo).FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<ResProductListObj> GetAllProductsByCategory(ReqGetProductListByCategoryObj req)
        {
            ResProductListObj res = new ResProductListObj();

            res.ListProductObj = (from c in context.Products
                                  select new ResProductObj
                                  {
                                      ProductID = c.ProductID,
                                      ProductCode = c.ProductCode,
                                      ProductName = c.ProductName,
                                      Stock = c.Stock,
                                      Price = c.Price,
                                      CategoryId = c.CategoryId,
                                  }).Where(x => x.CategoryId == req.CategoryId).ToList();
            return res;
        }

        public async Task<ResProductListObj> GetAllProducts()
        {
            ResProductListObj res = new ResProductListObj();

            res.ListProductObj = (from c in context.Products
                                  select new ResProductObj
                                  {
                                      ProductID = c.ProductID,
                                      ProductCode = c.ProductCode,
                                      ProductName = c.ProductName,
                                      Stock = c.Stock,
                                      Price = c.Price,
                                      CategoryId = c.CategoryId,
                                  }).ToList();
            return res;
        }

        public async Task<ResListProductAndCategoryObj> GetAllProductAndCategoryList()
        {
            ResListProductAndCategoryObj res = new ResListProductAndCategoryObj();
            res.ListProductByCategoryIdObj = (from p in context.Products
                                              join c in context.Category on p.CategoryId equals c.CategoryID
                                              //orderby p.ProductID ascending
                                              select new ResProductAndCategoryObj
                                              {
                                                  ProductId = p.ProductID,
                                                  ProductCode = p.ProductCode,
                                                  ProductName = p.ProductName,
                                                  Stock = p.Stock,
                                                  Price = p.Price,
                                                  CategoryId = p.CategoryId,
                                                  CategoryName = c.CategoryName,
                                                  IsParent = c.IsParent,
                                                  ParentId = c.ParentId,
                                              }).ToList();
            return res;
        }
    } 
}
