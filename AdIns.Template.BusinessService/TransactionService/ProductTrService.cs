using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Service.QueryService;
using AdIns.Template.BusinessService.TransactionObjectService;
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
        public async Task AddProduct(ReqAddProductObj request)
        {
            ReqByCodeObj req = new()
            {
                Code = request.ProductCode
            };
            Product currentProduct = iProductTrObService.GetProductByCode(req).Result;
            if(currentProduct != null)
            {
                throw new Exception("duplicate");
            }
            ReqByIdObj reqId = new()
            {
                Id = request.CategoryId
            };
            ResCategoryObj category = await iCategoryTrObService.GetCategoryById(reqId);
            if (category == null)
            {
                throw new Exception("category missing");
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
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            ReqByIdObj req = new()
            {
                Id = request.Id
            };
            Product currentProductById = await iProductTrObService.GetProductById(req);
            if (currentProductById == null)
            {
                throw new Exception("product missing");
            }
            ReqByCodeObj reqCode = new()
            {
                Code = request.ProductCode
            };
            Product currentProductByCode = iProductTrObService.GetProductByCode(reqCode).Result;
            if (currentProductByCode != null && currentProductByCode.ProductId != request.Id)
            {
                throw new Exception("duplicate");
            }
            currentProductById.ProductName = String.IsNullOrWhiteSpace(request.ProductName) ? currentProductById.ProductName : request.ProductName;
            currentProductById.ProductCode = String.IsNullOrWhiteSpace(request.ProductCode) ? currentProductById.ProductCode : request.ProductCode;
            currentProductById.Stock = request.Stock;
            currentProductById.Price = request.Price;
            currentProductById.CategoryId = request.CategoryId;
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
