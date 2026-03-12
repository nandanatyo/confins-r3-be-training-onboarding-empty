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
using AdIns.Template.DTO.Response.Category;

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
            ICategoryTrObService iCategoryTrObService
            ): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddProductObj request)
        {
            ReqByNameObj reqProductName = new ReqByNameObj()
            {
                name = request.ProductName
            };

            Product currentProduct = iProductTrObService.GetProductByName(reqProductName).Result;
            if (currentProduct != null)
            {
                throw new Exception("Produk udah ada");
            }

            ReqByIdObj reqCategoryId = new ReqByIdObj()
            {
                id = request.CategoryId
            };

            ResCategoryObj category = iCategoryTrObService.GetCategoryById(reqCategoryId).Result;

            if (category == null) 
            {
                throw new Exception("Kategori gak ada");
            }

            Product newProduct = new Product()
            {
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                Stock = request.Stock,
                Price = request.Price,
                CategoryId = request.CategoryId
            };

            try
            {
                await repository.AddAsync(newProduct);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj() 
            {
                id = request.ProductId
            };

            //ResProductObj currProduct = iProductTrObService.GetProductById(reqById).Result;
            //if (currProduct == null)
            //{
            //    throw new Exception("Produk gak ketemu");
            //}

            Product currProduct = iProductTrObService.GetProductByIdEnt(reqById).Result;
            if (currProduct == null) 
            {
                throw new Exception("Produk gak ketemu");
            }

            ReqByIdObj reqCategoryId = new ReqByIdObj()
            {
                id = request.CategoryId
            };

            ResCategoryObj category = iCategoryTrObService.GetCategoryById(reqCategoryId).Result;
            if (category == null)
            {
                throw new Exception("Kategori gak ada");
            }

            currProduct.ProductCode = request.ProductCode;
            currProduct.ProductName = request.ProductName;
            currProduct.Stock = request.Stock;
            currProduct.Price = request.Price;
            currProduct.CategoryId = request.CategoryId;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj request)
        {
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = request.ProductId
            };
            Product currProduct = iProductTrObService.GetProductByIdEnt(reqById).Result;
            if (currProduct == null)
            {
                throw new Exception("Produk gak ketemu");
            }
            repository.Remove(currProduct);
            repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Product> GetProductByCode(ReqGetProductByCodeObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                orderNo = request.ProductCode
            };
            Product currProduct = iProductTrObService.GetProductByCode(reqByCode).Result;

            return currProduct;
        }
    }
}
