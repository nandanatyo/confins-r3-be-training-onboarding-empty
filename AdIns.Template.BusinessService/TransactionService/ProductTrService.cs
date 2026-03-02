using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly IProductTrObService iProductTrObService;

        public ProductTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, ICategoryTrObService iCategoryTrObService, 
            IProductTrObService iProductTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditProduct(ReqAddEditProductObj req)
        {
            // Validasi product exist
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.ProductCode
            };

            Product currentProduct = iProductTrObService.GetProductByProductCode(reqByCodeObj).Result;

            // Validasi kategori
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.CategoryId
            };
            Category categoryIsExist = iCategoryTrObService.GetCategoryById(reqByIdObj).Result;

            // Business logic
            // 1. Kalau category kosong, throw error
            // 2. Kalau product exist == update
            // 3. Kalau product kosong == add

            if(categoryIsExist == null)
            {
                // thrwo error
                string[] err = { "CategoryId" + req.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            if(currentProduct != null)
            {
                // update
                currentProduct.CategoryId = req.CategoryId;
                currentProduct.ProductName = req.ProductName;
            } else
            {
                // add
                Product newProduct = new Product()
                {
                    ProductName = req.ProductName,
                    ProductCode = req.ProductCode,
                    Price = req.Price,
                    Stock = req.Stock,
                    CategoryId = req.CategoryId
                };
                await repository.AddAsync(newProduct);
            }
            await repository.SaveChangesAsync();
        }
    }
}
