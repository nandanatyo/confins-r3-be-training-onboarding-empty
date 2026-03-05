using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
            Product product = context.Products.Where(x => x.ProductId == req.Id).FirstOrDefaultAsync().Result;

            ResProductObj res = new ResProductObj();
            res.ProductId = product.ProductId;
            res.ProductCode = product.ProductCode;
            res.ProductName = product.ProductName;
            res.Stock = product.Stock;
            res.Price = product.Price;
            res.CategoryId = product.CategoryId;

            return res;
        }

        public async Task<Product> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = context.Products.Where(x => x.ProductCode == req.Code).FirstOrDefaultAsync().Result;

            return product;
        }



        public async Task<ResProductListObj> GetAllProducts()
        {
            ResProductListObj res = new ResProductListObj();

            res.ListProductObj = (from p in context.Products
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
                                      IsParent  = c.IsParent ,
                                      ParentId = c.ParentId
                                  }).ToList();

            return res;
        }

        public async Task<ResProductListObj> GetListProductsByCategoryId(ReqByIdObj req)
        {
            ResProductListObj res = new ResProductListObj();
            res.ListProductObj = (from p in context.Products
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
                                      ParentId = c.ParentId
                                  }).ToList();
            return res;
        }
    }
}
