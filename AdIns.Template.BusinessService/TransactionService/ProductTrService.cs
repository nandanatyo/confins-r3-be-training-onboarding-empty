using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;

        public ProductTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IProductTrObService iProductTrObService, 
            ICategoryTrObService iCategoryTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditProduct(ReqAddEditProductObj request)
        {
            //ReqByNameObj req = new ReqByNameObj()
            //{
            //    name = request.ProductName
            //};
            //Product currentProduct = iProductTrObService.GetProductByName(req).Result;
            //if (currentProduct != null)
            //{
            //    // THROW ERROR
            //}

            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };
            Product currentProduct = iProductTrObService.GetProductByCode(reqByCodeObj).Result;
            
            ReqByIdObj reqId = new ReqByIdObj()
            {
                id = request.CategoryId
            };
            ResCategoryObj currentCategory = iCategoryTrObService.GetCategoryById(reqId).Result;


            if (currentCategory == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    new[] {"categoryId: "+currentCategory.CategoryId+" not found"});
            }


            try
            {
                    if (currentProduct != null)
                {
                    // Update
                    currentProduct.CategoryId = request.CategoryId;
                    currentProduct.ProductName = request.ProductName;
                }
                else
                {
                    Product newProduct = new Product()
                    {
                        ProductName = request.ProductName,
                        ProductCode = request.ProductCode,
                        Stock = request.Stock,
                        Price = request.Price,
                        CategoryId = request.CategoryId
                    };

                
                    await repository.AddAsync(newProduct);
                    
                
                }
                await repository.SaveChangesAsync();
            }
                catch (Exception ex)
                {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
