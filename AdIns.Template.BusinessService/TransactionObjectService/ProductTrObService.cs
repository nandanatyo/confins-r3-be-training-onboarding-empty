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

        //public async Task<ResProductListObj> GetAllProducts()
        //{
        //    ResProductListObj res = new ResProductListObj();
        //    res.ListProductObj = (from c in context.Product
        //                          select new ResProductObj
        //                          {
        //                              ProductId = c.ProductId,
        //                              ProductName = c.ProductName,
        //                              ProductCode = c.ProductCode,
        //                              Stock = c.Stock,
        //                              Price = c.Price,
        //                              CategoryId = c.CategoryId
        //                          }).ToList();
        //    return res;
        //}

        public async Task<Product> GetProductByCode(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.Code)
                .FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x=>x.ProductName == req.name)
                .FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<Product> GetProductById(ReqByIdObj req)
        {
            Product product = context.Product.Where(x => x.ProductId == req.id)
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
