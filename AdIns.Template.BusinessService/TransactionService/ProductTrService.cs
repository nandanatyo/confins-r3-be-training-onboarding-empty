using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;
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
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;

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
        public async Task AddProduct(ReqAddProductObj req)
        {
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.ProductCode
            };

            Product currentProduct = iProductTrObService.GetProductByCode(reqByCodeObj).Result;

            //var categoryExists = await context.Set<Category>()
            //                          .AnyAsync(c => c.CategoryId == request.CategoryId);

            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.CategoryId
            };
            Category categoryExists = iCategoryTrObService.GetCategoryById(reqByIdObj).Result;

            //kalo kategori kosong kita throw error
            //if(!categoryExists)
            if (categoryExists == null)
            {
                //throw new Exception("CategoryId does not exist. Cannot add product.");
                string[] err = { "categoryId " + req.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }
            if(currentProduct!=null)
            {
                //edit
                currentProduct.CategoryId = req.CategoryId;
                currentProduct.ProductName = req.ProductName;
            }
            else
            {
                Product newProduct = new Product()
                {
                    ProductName = req.ProductName,
                    ProductCode = req.ProductCode,
                    Stock = req.stock,
                    Price = req.price,
                    CategoryId = req.CategoryId

                };
                await repository.AddAsync(newProduct);
            }
            await repository.SaveChangesAsync();
                

         

            //try
            //{
            //    await repository.AddAsync(newProduct);
            //    await repository.SaveChangesAsync();
            //}
            //catch (Exception ex)
            //{
            //    throw new Exception(ex.InnerException.ToString());
            //}
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqByCodeObj req)
        {
            // Find product by code
            Product currentProduct = await iProductTrObService.GetProductByCode(req);

            // If product not found → throw error
            if (currentProduct == null)
            {
                string[] err = { "productCode " + req.code };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            // Delete product
            repository.Remove(currentProduct);

            // Save changes
            await repository.SaveChangesAsync();
        }
    }
}
