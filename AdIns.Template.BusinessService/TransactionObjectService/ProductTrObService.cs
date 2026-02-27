using AdIns.Core.Service;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.product;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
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

        public ProductTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResProductObj> GetProductById (ReqByIdObj req)
        {
            Product product = context.Product.e(x => x.RefAddrId == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            ResProductObj res = new ResProductObj();
            res.ProductId = product.ProductId;
            res.ProductCode = product.ProductCode;
            res.ProductName = product.ProductName;
            res.Stock = product.Stock;
            res.Price = product.Price;
            res.CategoryId = product.CategoryId;
            return res;
        }
        public async Task<Product> GetProductByName (ReqByNameObj req)
        {
            Product product = context.Product.e(x => x.RefAddrId == req.id)
                .FirstOrDefaultAsync().Result;
            return product;
        }

        public async Task<ResProductListObj> GetAllProduct()
        {
            ResProductListObj res = new ResProductListObj();
            res.ListProductObj = (from c in context.Product
                                  select new ResProductObj
                                  {
                                      ProductId = c.ProductId,
                                      ProductCode = c.ProductCode,
                                      ProductName = c.ProductName,
                                      Stock = c.Stock,
                                      Price = c.Price,
                                      CategoryId = c.CategoryId
                                  }).ToList();
            return res;
        }

    }
}
