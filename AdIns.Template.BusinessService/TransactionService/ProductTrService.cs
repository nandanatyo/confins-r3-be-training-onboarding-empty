using System;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IProductTrObjService iProductTrObjService;
        private readonly ICategoryTrObjService iCategoryTrObjService;

        public ProductTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor,
            Func<BaseDbContext, IRepository> _repository, IProductTrObjService _iProductTrObjService,
            ICategoryTrObjService _iCategoryTrObjService) : base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(_context);
            this.iProductTrObjService = _iProductTrObjService;
            this.iCategoryTrObjService = _iCategoryTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddCustAndCustAddr request)
        {
            ReqByNameObj mRequest = new ReqByNameObj()
            {
                Name = request.ProductName
            };
            ResProductObj currProduct = iProductTrObjService.GetProductByName(mRequest).Result;
            if (currProduct == null)
            {
                // Throw
            }

            // Penjagaan category
            ReqByIdObj cRequest = new ReqByIdObj()
            {
                Id = request.CategoryId
            };
            ResCategoryObj currCategory = iCategoryTrObjService.GetCategoryById(cRequest).Result;
            if (currCategory == null)
            {
                // Throw
                throw new Exception("Category not available");
            }

            Product newProduct = new Product()
            {
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                Stock = (int) request.Stock,
                Price = request.Price,
                CategoryId = request.CategoryId
            };


            try
            {
                await repository.AddAsync(newProduct);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            // Ambil code -> edit nama
            ReqByCodeObj mRequest = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };
            Product currProduct = iProductTrObjService.GetProductByCode(mRequest).Result;
            if (currProduct == null)
            {
                // Throw empty
                throw new Exception("Product not available");
            }

            currProduct.ProductName = request.ProductName;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj request)
        {
            ReqByCodeObj mRequest = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };
            Product currProduct = iProductTrObjService.GetProductByCode(mRequest).Result;
            if (currProduct == null)
            {
                // Throw empty
                throw new Exception("Product not available");
            }

            try
            {
                repository.Remove(currProduct);
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }
    }
}

