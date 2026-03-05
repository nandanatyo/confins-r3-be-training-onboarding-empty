using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Google.Rpc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private ICategoryTrObService iCategoryTrObService;
        private IProductTrObService iProductTrObService;
        public ProductTrService(
           TemplateContext context,
           IHttpContextAccessor iHttpContextAccessor,
           Func<BaseDbContext, IRepository> repository,
           ICategoryTrObService iCategoryTrObService,
           IProductTrObService iProductTrObService
            ) : base(iHttpContextAccessor)
        {
           this.context = context;
           this.repository = repository(context);
           this.iProductTrObService = iProductTrObService;
           this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditProduct(ReqAddProductObj req)
        {
            //validasi product exist based on product code
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.ProductCode,
            };

            ProductObj currentProduct = await iProductTrObService.GetProductByProductCode(reqByCodeObj);

            //validasi category harus exist
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = req.CategoryId
            };
            Category categoryIsExist = iCategoryTrObService.GetCategoryById
                (reqByIdObj).Result;

            //bisnis logic
            //kalau category kosong throw error
            //kalau productnya exist == update
            //kalau productnya kosong == add

            if (categoryIsExist == null )
            {
                //throw error
                string[] err = { "categoryId" + req.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND,
                    err);
            }

            if (currentProduct != null)
            {
                //update
                currentProduct.CategoryId = req.CategoryId;
                currentProduct.ProductName = req.ProductName;
            }
            else
            {
                Product newProduct = new Product()
                {
                    ProductName = req.ProductName,
                    ProductCode = req.ProductCode,
                    Price = req.Price,
                    Stock = req.Stock,
                    CategoryId = req.CategoryId,
                };
                await repository .AddAsync(newProduct);
            }
            await repository.SaveChangesAsync();
        }  
    }
        
}