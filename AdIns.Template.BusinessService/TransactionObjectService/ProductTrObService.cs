using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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
        public async Task<ResListProductObj> GetAllProductList()
        {
            ResListProductObj res = new ResListProductObj();
            res.ListProduct = (from p in context.Product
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
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<Product> GetProductByProductCode(ReqByCodeObj req)
        {
            var result = context.Product.Where(x => x.ProductCode == req.Code)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.PRODUCT_CODE_NOT_FOUND,
                    new[] { req.Code });
            }

            return await Task.FromResult(result);
        }

        public async Task<Product> GetProductByProductId(ReqByIdObj req)
        {
            var result = context.Product.Where(x => x.ProductId == req.id)
                .AsNoTracking()
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.PRODUCT_ID_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }

        public async Task<ResListProductObj> GetProductListByCategoryId(ReqByIdObj req)
        {
            ResListProductObj res = new ResListProductObj();
            res.ListProduct = (from p in context.Product
                               where p.CategoryId == req.id
                               select new ProductObj
                               {
                                   ProductId = p.ProductId,
                                   ProductCode = p.ProductCode,
                                   ProductName = p.ProductName,
                                   Price = p.Price,
                                   Stock = p.Stock,
                                   CategoryId = p.CategoryId,
                               }).AsNoTracking().ToList();
            return res;
        }
    }
}
