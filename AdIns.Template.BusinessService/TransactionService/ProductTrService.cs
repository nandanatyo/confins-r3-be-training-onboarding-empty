using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;

        public ProductTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService, ICategoryTrObService iCategoryTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddEditProductObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };

            Product currProduct = iProductTrObService.GetProductByProductCode(reqByCode).Result; 

            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.CategoryId
            };

            ResCategoryObj isExist = iCategoryTrObService.GetCategoryById(reqById).Result;

            if (isExist == null)
            {
                throw new Exception("gada category");
            }

            if (currProduct != null)
            {
                throw new Exception("produk udah ada");
            }
            else
            {
                Product newProduct = new Product()
                {
                    ProductCode = request.ProductCode,
                    ProductName = request.ProductName,
                    Price = request.Price,
                    Stock = request.Stock,
                    CategoryId = request.CategoryId
                };
                await repository.AddAsync(newProduct);
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqByCodeObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.Code
            };

            Product isExist = iProductTrObService.GetProductByProductCode(reqByCode).Result;

            if (isExist == null)
            {
                string[] err = { "Code " + request.Code };
                throw new Exception("Gada data");
            }

            repository.Remove(isExist);
            await repository.SaveChangesAsync();
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqAddEditProductObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };

            Product currProduct = iProductTrObService.GetProductByProductCode(reqByCode).Result; 

            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.CategoryId
            };

            ResCategoryObj isExist = iCategoryTrObService.GetCategoryById(reqById).Result;

            if (isExist == null)
            {
                throw new Exception("gada data");
            }

            if (currProduct != null)
            {
                currProduct.ProductName = request.ProductName;
                currProduct.Price = request.Price;
                currProduct.Stock = request.Stock;
                currProduct.CategoryId = request.CategoryId;
            }
            else
            {
                throw new Exception("Gada data");
            }

            await repository.SaveChangesAsync();
        }



    }

}
