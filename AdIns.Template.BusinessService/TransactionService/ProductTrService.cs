using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.refaddr;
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
    public class ProductTrService : BaseService, IProductTrService
    {
        private TemplateContext context;
        private IRepository repository;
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

        public async Task AddProduct(ReqAddProductObj request)
        {
            ReqByCodeObj reqCode = new ReqByCodeObj()
            {
                code = request.ProductCode
            };

            ResProductObj currentProductCode = await iProductTrObService.GetProductByCode(reqCode);
            if (currentProductCode != null)
            {
                throw new Exception($"Product Code : {request.ProductCode} already exist");
            }

            ReqByNameObj reqName = new ReqByNameObj()
            {
                name = request.ProductName
            };

            Product currentProductName = iProductTrObService.GetProductByName(reqName).Result;
            if (currentProductName != null)
            {
                throw new Exception($"Product Name : {request.ProductName} already exist");
            }
            ReqByIdObj reqById = new ReqByIdObj()
            {
                id = request.CategoryId
            };
            ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqById);
            if (categoryObj == null)
            {

            }
            Product newProduct = new Product()
            {
                ProductCode = request.ProductCode,
                ProductName = request.ProductName,
                Stock = request.Stock,
                Price = request.Price,
                CategoryId = request.CategoryId,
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

        public async Task UpdProduct(ReqUpdProductObj request)
        {
            try
            {
                ReqByCodeObj reqCode = new ReqByCodeObj()
                {
                    code = request.ProductCode
                };

                ResProductObj currentProductCode = await iProductTrObService.GetProductByCode(reqCode);
                if (currentProductCode == null)
                {
                    throw new Exception($"Product Code : {reqCode} does not exist");
                }

                ReqByIdObj reqByCategoryId = new ReqByIdObj()
                {
                    id = request.CategoryId
                };
                ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqByCategoryId);
                if (categoryObj == null)
                {
                    throw new Exception($"Category Id : {reqByCategoryId} does not exist");
                }

                currentProductCode.ProductName = request.ProductName;
                currentProductCode.Stock = request.Stock;
                currentProductCode.Price = request.Price;
                currentProductCode.CategoryId = request.CategoryId;
                
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }

        public async Task DelProduct(ReqDelProductObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                code = request.ProductCode
            };
            ResProductObj productObj = await iProductTrObService.GetProductByCode(reqByCode);
            if (productObj == null)
            {
                throw new Exception($"Product Code : {request.ProductCode} does not exist");
            }

            try
            {
                repository.Remove(productObj);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
