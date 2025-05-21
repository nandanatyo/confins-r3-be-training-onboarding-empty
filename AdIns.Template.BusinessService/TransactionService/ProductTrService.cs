using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderH;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Azure.Core;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Ocsp;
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
        public async Task AddEditProduct(ReqAddEditProductObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };

            Product currProduct = iProductTrObService.GetProductByProductCode(reqByCode).Result; //Harus pake entity

            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.CategoryId
            };

            Category isExist = iCategoryTrObService.GetCategoryByCategoryId(reqById).Result;

            if (isExist == null)
            {
                string[] err = { "CategoryId " + request.CategoryId }; 
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (currProduct != null)
            {
                currProduct.ProductName = request.ProductName;
                currProduct.CategoryId = request.CategoryId;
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
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            repository.Remove(isExist);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProductRangeByListProductCode(ReqDeleteProductByListProductCode req)
        {
            List<Product> listProduct = context.Product.Where(x => req.ListProductCodes.Contains(x.ProductCode)).ToList();

            repository.RemoveRange(listProduct.ToList<object>());
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddProductRange(ReqAddListProductObj req)
        {
            List<ProductObj> listReq = req.ListProducts;
            List<Product> listNewProducts = new List<Product>();

            List<string> productCodes = listReq.Select(x => x.ProductCode).ToList();
            Product isExist = await context.Product.Where(x => productCodes.Contains(x.ProductCode)).FirstOrDefaultAsync(); //Validation

            if(isExist != null)
            {
                string[] err = { "Code " + isExist.ProductCode };
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, err);
            }

            foreach (ProductObj productObj in listReq)
            {
                Product newProduct = new Product()
                {
                    ProductCode = productObj.ProductCode,
                    ProductName = productObj.ProductName,
                    CategoryId = productObj.CategoryId
                };
                listNewProducts.Add(newProduct);
            }
            await repository.AddRangeAsync(listNewProducts.ToList<object>());
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategoryAndProduct(ReqAddCategoryAndListProductObj request)
        {
            //Untuk Category

            //Category Validation
            ReqByNameObj reqByName = new ReqByNameObj()
            {
                Name = request.CategoryName
            };

            Category category = iCategoryTrObService.GetCategoryByCategoryName(reqByName).Result;

            if (category != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            //IsParent validation
            if (request.IsParent)
            {
                ReqByIdObj reqParentId = new ReqByIdObj()
                {
                    Id = request.ParentId
                };

                Category parentExist = await iCategoryTrObService.GetCategoryByCategoryId(reqParentId);

                if (parentExist == null)
                {
                    string[] err = { "ParentID " + request.ParentId }; 
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }
            }

            //Adding Category
            Category newCategory = new Category()
            {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent,
            };

            if (request.IsParent)
            {
                newCategory.ParentId = request.ParentId;
            }

            //Untuk Product
            //Product Validation
            List<ProductObj> listReq = request.ListProduct.ListProducts;

            List<string> productCodes = listReq.Select(x => x.ProductCode).ToList();
            Product isExist = await context.Product.Where(x => productCodes.Contains(x.ProductCode)).FirstOrDefaultAsync(); //Validation

            if (isExist != null)
            {
                string[] err = { "Code " + isExist.ProductCode };
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE, err);
            }

            //Adding Products to Category
            foreach (ProductObj productObj in listReq)
            {
                Product newProduct = new Product()
                {
                    ProductCode = productObj.ProductCode,
                    ProductName = productObj.ProductName,
                    Price = productObj.Price,
                    Stock = productObj.Stock
                };
                newCategory.Products.Add(newProduct);
            }

            await repository.AddAsync(newCategory);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditProduct(ReqAddEditProductObj request)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                Code = request.ProductCode
            };

            Product currProduct = iProductTrObService.GetProductByProductCode(reqByCode).Result; //Harus pake entity

            ReqByIdObj reqById = new ReqByIdObj()
            {
                Id = request.CategoryId
            };

            Category isExist = iCategoryTrObService.GetCategoryByCategoryId(reqById).Result;

            if (isExist == null)
            {
                string[] err = { "CategoryId " + request.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if (currProduct != null)
            {
                currProduct.ProductName = request.ProductName;
                currProduct.Price = request.Price;
                currProduct.Stock = request.Stock;
                currProduct.CategoryId = request.CategoryId;
            } else
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_CODE);
            }

            await repository.SaveChangesAsync();
        }



    }


}
