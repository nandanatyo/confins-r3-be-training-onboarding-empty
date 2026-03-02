using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Service.QueryService;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.RefAddr;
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
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;
        public ProductTrService(TemplateContext context, IHttpContextAccessor ContextAncessor, 
            Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService,
            ICategoryTrObService iCategoryTrObService) 
            : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }
        
        [Decorate(typeof(TransactionHandler))]
        public async Task<Product> AddProduct(ReqAddProductObj request)
        {
            ReqByCodeObj req = new()
            {
                Code = request.ProductCode
            };
            Product currentProduct = iProductTrObService.GetProductByCode(req).Result;
            if(currentProduct != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, new[]
                {
                    "Product Code " + request.ProductCode
                });
            }
            ReqByIdObj reqId = new()
            {
                Id = request.CategoryId
            };
            ResCategoryObj category = await iCategoryTrObService.GetCategoryById(reqId);
            if (category == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                 {
                    "Category id " + request.CategoryId
                });
            }
            Product newProduct = new()
            {
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                Stock = request.Stock,
                Price = request.Price,
                CategoryId = category.CategoryId 
            };
            try
            {
                await repository.AddAsync(newProduct);
                await repository.SaveChangesAsync();
                return newProduct;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            ReqByCodeObj reqCode = new()
            {
                Code = request.ProductCode
            };
            Product currentProduct = await iProductTrObService.GetProductByCode(reqCode);
            if (currentProduct == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Product code " + request.ProductCode
                });
            }
            ReqByIdObj reqId = new()
            {
                Id = request.CategoryId
            };
            ResCategoryObj existing = await iCategoryTrObService.GetCategoryById(reqId);
            if(existing == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[]
                {
                    "Category id " + request.CategoryId
                });
            }
            currentProduct.ProductName = String.IsNullOrWhiteSpace(request.ProductName) ? currentProduct.ProductName : request.ProductName;
            currentProduct.ProductCode = String.IsNullOrWhiteSpace(request.ProductCode) ? currentProduct.ProductCode : request.ProductCode;
            currentProduct.Stock = request.Stock;
            currentProduct.Price = request.Price;
            currentProduct.CategoryId = request.CategoryId;
            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof (TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj request)
        {
            ReqByIdObj req = new()
            {
                Id = request.Id
            };
            Product currentProduct = await iProductTrObService.GetProductById(req);
            if (currentProduct == null)
            {
                throw new Exception("product missing");
            }
            try
            {
                repository.Remove(currentProduct);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
