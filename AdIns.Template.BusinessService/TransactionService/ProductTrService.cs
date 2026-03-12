using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;
        public ProductTrService (TemplateContext context,
            IProductTrObService iProductTrObService, ICategoryTrObService iCategoryTrObService, 
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResProductObj> AddProduct(ReqAddProductObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                Name = request.ProductName,
            };

            Product currentProduct = iProductTrObService.GetProductByName(req).Result;
            if (currentProduct != null)
            {
                // THROW Error
                throw new Exception("Current product already exist");
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if(request.Stock < 0)
            {
                throw new Exception("Stock cannot be less than zero!");
            }

            if(request.Price < 0)
            {
                throw new Exception("Price cannot be less than zero!");
            }

            ResCategoryObj categoryExist = await iCategoryTrObService.GetCategoryById(new ReqByIdObj() { Id = request.CategoryId });
            if (categoryExist == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            Product newProduct = new Product()
            {
                ProductName = request.ProductName,
                ProductCode = request.ProductCode,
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

            return new ResProductObj
            {
                ProductId = newProduct.ProductId,
                ProductName = newProduct.ProductName,
                ProductCode = newProduct.ProductCode,
                Stock = newProduct.Stock,
                Price = newProduct.Price,
                CategoryId = newProduct.CategoryId
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqByIdObj request)
        {
            ReqByIdObj req = new ReqByIdObj()
            {
                Id = request.Id,
            };

            Product product = await iProductTrObService.GetProductByIdNoTracking(req);

            if(product == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(product);
                await repository.SaveChangesAsync();
            } catch (Exception ex)
            {
                throw new Exception("Failed to delete!" + ex.InnerException?.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            var existingProduct = await context.Product.Where(x => x.ProductId == request.ProductId)
                .FirstOrDefaultAsync();

            if(existingProduct == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                existingProduct.ProductName = request.ProductName;
                existingProduct.ProductCode = request.ProductCode;
                existingProduct.Price = request.Price;
                existingProduct.Stock = request.Stock;
                existingProduct.CategoryId = request.CategoryId;

                await repository.SaveChangesAsync();
            } catch(Exception ex)
            {
                throw new Exception("Failed to update product!" + ex.InnerException?.Message);
            }
        }
    }
}
