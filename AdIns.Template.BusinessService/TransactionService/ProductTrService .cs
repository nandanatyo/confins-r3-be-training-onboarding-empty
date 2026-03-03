using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DataModel.Entities;


namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private readonly IRepository repository;
        private readonly TemplateContext context;
        private readonly IProductTrObService productTrObService;
        private readonly ICategoryTrObService categoryTrObService;

        public ProductTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService productTrObService,
            ICategoryTrObService categoryTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.productTrObService = productTrObService;
            this.categoryTrObService = categoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddProductObj req)
        {
            var category = await categoryTrObService
                .GetCategoryById(new ReqByIdObj { Id = req.CategoryId });

            if (category == null)
                throw new Exception("Category not exist");

            if (await productTrObService.GetByCode(req.ProductCode) != null)
                throw new Exception("ProductCode already exists");

            if (await productTrObService.GetByName(req.ProductName) != null)
                throw new Exception("ProductName already exists");

            var product = new Product
            {
                ProductCode = req.ProductCode,
                ProductName = req.ProductName,
                Stock = req.Stock,
                Price = req.Price,
                CategoryId = req.CategoryId
            };

            await repository.AddAsync(product);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj req)
        {
            var product = await context.Product
                .FirstOrDefaultAsync(x => x.ProductId == req.ProductId);

            if (product == null)
                throw new Exception("Product not exist");

            var category = await categoryTrObService
                .GetCategoryById(new ReqByIdObj { Id = req.CategoryId });

            if (category == null)
                throw new Exception("Category not exist");

            var duplicateCode = await context.Product
                .FirstOrDefaultAsync(x =>
                    x.ProductCode == req.ProductCode &&
                    x.ProductId != req.ProductId);

            if (duplicateCode != null)
                throw new Exception("ProductCode already exists");

            var duplicateName = await context.Product
                .FirstOrDefaultAsync(x =>
                    x.ProductName == req.ProductName &&
                    x.ProductId != req.ProductId);

            if (duplicateName != null)
                throw new Exception("ProductName already exists");

            product.ProductCode = req.ProductCode;
            product.ProductName = req.ProductName;
            product.Stock = req.Stock;
            product.Price = req.Price;
            product.CategoryId = req.CategoryId;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj req)
        {
            var product = await context.Product
                .FirstOrDefaultAsync(x => x.ProductId == req.ProductId);

            if (product == null)
                throw new Exception("Product not exist");

            context.Product.Remove(product);
            await repository.SaveChangesAsync();
        }
    }


}
