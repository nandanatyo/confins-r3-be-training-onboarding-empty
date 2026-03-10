using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.category;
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
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private ICategoryTrObService iCategoryTrObService;
        private IProductTrObService iProductTrObService;
    


    public ProductTrService(TemplateContext context,
        IHttpContextAccessor iHttpContextAccessor,
        Func<BaseDbContext, IRepository> repository,
        ICategoryTrObService iCategoryTrObService,
        IProductTrObService iProductTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditProduct(ReqAddEditProductObj req)
        {
            //validasi product exists based on product code

            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.ProductCode
            };

            Product currentProduct = iProductTrObService.GetProductByProductCode(req.ProductCode).Result;



            //validasi category harus exist
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                Id = req.CategoryId
            };
            ResCategoryObj categoryIsExist = iCategoryTrObService.GetCategoryById(reqByIdObj).Result;

            //bisnis logic
            // kalau kategori kosong maka throw error
            // kalau product exist == update
            // kalau product kosong == add


            if(categoryIsExist == null)
            {
                //throw error
                string[] err = { "categoryId" + req.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }


            if (currentProduct != null)
            {
                //update
                currentProduct.CategoryId = req.CategoryId;
                currentProduct.ProductName = req.ProductName;
            }
            else
            {
                //insert
                Product newProduct = new Product()
                {
                    ProductName = req.ProductName,
                    ProductCode = req.ProductCode,
                    Price = req.Price,
                    Stock = req.Stock,
                    CategoryId = req.CategoryId,
                };

                await repository.AddAsync(newProduct);
            }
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
