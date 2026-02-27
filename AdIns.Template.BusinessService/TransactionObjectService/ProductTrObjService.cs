using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Foundation.DTO.Response.RefCustAddrAttr;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class ProductTrObjService : BaseService, IProductTrObjService
    {
        private readonly TemplateContext context;

        public ProductTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<ResProductObj> GetProductById(ReqByIdObj request)
        {
            Product product = context.Product.Where(a => a.ProductId == request.Id).AsNoTracking().FirstOrDefaultAsync().Result;

            ResCategoryObj responseCategory = new ResCategoryObj();
            responseCategory.CategoryId = product.Categories.CategoryId;
            responseCategory.CategoryName = product.Categories.CategoryName;
            responseCategory.IsParent = product.Categories.IsParent;
            responseCategory.ParentId = product.Categories.ParentId;

            ResProductObj response = new ResProductObj();
            response.ProductId = product.ProductId;
            response.ProductCode = product.ProductCode;
            response.ProductName = product.ProductName;
            response.Stock = product.Stock;
            response.Price = product.Price;
            response.Category = responseCategory;

            return response;
        }

        public async Task<Product> GetProductByName(ReqByNameObj request)
        {
            Product response = context.Product.Where(a => a.ProductName == request.Name).FirstOrDefaultAsync().Result;
            return response;
        }

        public async Task<ResProductListObj> GetAllProduct()
        {
            ResProductListObj response = new ResProductListObj();
            response.ListProducts = (from a in context.Product
                                     select new ResProductObj
                                     {
                                         ProductId = a.ProductId,
                                         ProductCode = a.ProductCode,
                                         ProductName = a.ProductName,
                                         Stock = a.Stock,
                                         Price = a.Price,
                                         Category = a.CategoryId == null? null : new ResCategoryObj
                                         {
                                             CategoryId = a.Categories.CategoryId,
                                             CategoryName = a.Categories.CategoryName,
                                             IsParent = a.Categories.IsParent,
                                             ParentId = a.Categories.ParentId
                                         }
                                     }).ToList();
            return response;
        }
    }
}
