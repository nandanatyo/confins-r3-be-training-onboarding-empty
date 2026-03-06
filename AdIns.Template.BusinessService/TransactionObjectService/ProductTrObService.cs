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
        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResProductObj> GetProductById(ReqByIdObj req)
        {
            try
            {
                Product product = context.Product.Where(x => x.ProductId == req.id).AsNoTracking().FirstOrDefaultAsync().Result;

                ResProductObj res = new ResProductObj();
                res.ProductId = product.ProductId;
                res.ProductCode = product.ProductCode;
                res.ProductName = product.ProductName;
                res.Stock = product.Stock;
                res.Price = product.Price;
                res.CategoryId = product.CategoryId;
                return res;
            }
            catch
            {
                throw new Exception($"Product With Id : {req.id} does not exist");
            }
        }

        public async Task<ResProductObj> GetProductByCode(ReqByCodeObj req)
        {
            var res = (from p in context.Product
                       join c in context.Category
                       on p.CategoryId equals c.CategoryId
                       where p.ProductCode == req.code
                       select new ResProductObj
                       {
                           ProductId = p.ProductId,
                           ProductCode = p.ProductCode,
                           ProductName = p.ProductName,
                           Stock = p.Stock,
                           Price = p.Price,
                           CategoryId = p.CategoryId,
                           CategoryName = c.CategoryName,
                           IsParent = c.IsParent,
                           ParentId = c.ParentId
                       }).AsNoTracking()
                   .FirstOrDefaultAsync().Result;

            return res;
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x => x.ProductName == req.name).FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<ResProductListObj> GetAllProductsByCategoryId(ReqByIdObj req)
        {
            ResProductListObj res = new ResProductListObj();
            res.ListProductObj = (from p in context.Product
                                  where p.CategoryId == req.id
                                  select new ResProductObj
                                  {
                                      ProductId = p.ProductId,
                                      ProductCode = p.ProductCode,
                                      ProductName = p.ProductName,
                                      Stock = p.Stock,
                                      Price = p.Price,
                                      CategoryId = p.CategoryId,
                                  }).ToList();
            return res;
        }

        public async Task<ResProductListObj> GetAllProductData()
        {
            ResProductListObj res = new ResProductListObj();

            res.ListProductObj = (from p in context.Product
                                  join c in context.Category
                                  on p.CategoryId equals c.CategoryId
                                  orderby p.ProductId ascending
                                  select new ResProductObj
                                  {
                                      ProductId = p.ProductId,
                                      ProductCode = p.ProductCode,
                                      ProductName = p.ProductName,
                                      Stock = p.Stock,
                                      Price = p.Price,
                                      CategoryId = p.CategoryId,
                                      CategoryName = c.CategoryName,
                                      IsParent = c.IsParent,
                                      ParentId = c.ParentId
                                  }).ToList();

            return res;
        }
    }
}

//ParentCategory = c.IsParent
//  ? c.CategoryName
//  : context.Category.Where(cp => cp.CategoryId == c.ParentId).Select(cp => cp.CategoryName).FirstOrDefault(),
//ChildCategory = c.IsParent ? null : c.CategoryName,