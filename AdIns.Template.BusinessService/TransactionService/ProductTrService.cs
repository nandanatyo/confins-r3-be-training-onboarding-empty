using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;

using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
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
    public class ProductTrService:BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IProductTrObService iProductTrObService;
        private readonly ICategoryTrObService iCategoryTrObService;

        public ProductTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IProductTrObService iProductTrObService, 
            ICategoryTrObService iCategoryTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = iProductTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }
        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddProductObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = request.ProductName
            };

            Product currentProduct = iProductTrObService.GetProductByName(req).Result;

            if (currentProduct != null)
            {
                //THROW ERROR
            }

            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.CategoryId
            };
            ResCategoryObj ProductObj = await iCategoryTrObService.GetCategoryById(reqById);
            if (ProductObj != null)
            {
                //throw error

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

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqEditProductObj request)
        {
            try
            {
                ReqByCodeObj req = new ReqByCodeObj()
                {
                    code = request.ProductCode
                };

                Product product = await iProductTrObService.GetProductByCodeForEdit(req);
                if (product == null)
                {
                    throw new Exception("Product doesn't exist");
                }
                else
                {
                    product.ProductName = request.ProductName;
                    product.ProductCode = request.ProductCode;
                    product.Stock = request.Stock;
                    product.Price = request.Price;
                    product.CategoryId = request.CategoryId;

                    await repository.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj request)
        {
            try
            {
                ReqByCodeObj req = new ReqByCodeObj()
                {
                    code = request.ProductCode
                };

                Product product = await iProductTrObService.GetProductByCodeForEdit(req);
                if (product == null)
                {
                    throw new Exception("Product doesn't exist");
                }
                else
                {
                    repository.Remove(product);
                    await repository.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

    }
}
