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
        public ProductTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }
        public async Task<ResProductObj> GetProductById(ReqByIdObj req)
        {
            Product product= context.Product.Where(x => x.ProductId== req.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;

            ResProductObj res = new ResProductObj();
            res.ProductId = product.ProductId;
            res.ProductName= product.ProductName;
            res.Stock = product.Stock;
            res.Price = product.Price;
            return res;
        }

        public async Task<Product> GetProductByName(ReqByNameObj req)
        {
            Product product = context.Product.Where(x => x.ProductName== req.name)
                .FirstOrDefaultAsync().Result;

            return product;
        }

        public async Task<ResProductObj> GetProductByProductCode(ReqByCodeObj req)
        {
            try
            {
                Product product = context.Product.Where(x => x.ProductCode == req.code)
                    .Include(x => x.Categories)
                    .FirstOrDefaultAsync().Result;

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
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        

        public async Task<Product> GetProductByCodeForEdit(ReqByCodeObj req)
        {
            Product product = context.Product.Where(x => x.ProductCode == req.code)
                .FirstOrDefaultAsync().Result;

            return product;
        }


    }
}
