using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService , IProductTrServices
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;

        public ProductTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService, ICategoryTrObService iCategoryTrObService,IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditProduct(ReqAddEditProductObj req)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj() { Code = req.ProductCode};

            

            //check category exist
                        ReqByIdObj reqById = new ReqByIdObj() { Id = req.CategoryId };

            Category category = iCategoryTrObService.GetCategoryByCategoryId(reqById).Result;

            if(category == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CATEGORY_NOT_FOUND, new[] { req.CategoryId.ToString() });
            }

            //check product exist
            Product prod = await context.Product.Where(x => x.ProductCode == req.ProductCode).FirstOrDefaultAsync();

            if (prod == null)
            {
                // insert product   
                Product product = new Product()
                {
                    ProductCode = req.ProductCode,
                    ProductName = req.ProductName,
                    Price = req.Price,
                    Stock = req.Stock,
                    CategoryId = req.CategoryId
                };
                await repository.AddAsync(product);
            }
            else
            {
                // untuk edit product
                prod.ProductName = req.ProductName;
                prod.Price = req.Price;
                prod.Stock = req.Stock;
                prod.CategoryId = req.CategoryId;
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqByCodeObj req)
        {
            // check apakah product yang ingin di delete exsist
            Product prod = iProductTrObService.GetProductByProductCode(req).Result;
            if(prod == null)
            {
                throw new AdInsCustomException(ExceptionConstant.PRODUCT_CODE_NOT_FOUND, new[]  { req.Code});
            }
            repository.Remove(prod);
            await repository.SaveChangesAsync();
        }
    }
}
