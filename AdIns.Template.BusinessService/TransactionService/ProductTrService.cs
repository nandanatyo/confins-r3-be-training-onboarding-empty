using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IProductTrObService iProductTrObService;

        public ProductTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddProductObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = request.ProductName
            };
            Product currentProduct = iProductTrObService.GetProductByName(req).Result;
            if (currentProduct == null)
            {
                // THROW ERROR
            }

            Product newProduct = new Product()
            {
                ProductName = request.ProductName,
                ProductCode = request.ProductCode,
                Stock = request.Stock,
                Price = request.Price,
                CategoryId = request.CategoryId
            };
            ReqByIdObj reqId = new ReqByIdObj()
            {
                id = request.CategoryId
            };
            Category currentCategory = iProductTrObService.GetCategoryById(reqId).Result;
            if (currentCategory == null)
            {
                // THROW ERROR
            }

        }
    }
}
