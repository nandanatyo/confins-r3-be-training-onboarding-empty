using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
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

        public ProductTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext,
            IRepository> repository,
            ICategoryTrObService iCategoryTrObservice,
            IProductTrObService iProductTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObservice;
            this.iProductTrObService = iProductTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Product> AddProduct(ReqAddProductObj req)
        {
            var existingName = await iProductTrObService.GetProductByName(
                new ReqByNameObj { name = req.ProductName });

            if (existingName != null)
                throw new Exception("Nama produk sudah digunakan");

            var existingCode = await iProductTrObService.GetProductByCode(
                new ReqByCodeObj { code = req.ProductCode });

            if (existingCode != null)
                throw new Exception("Product code sudah digunakan");

            var category = await iCategoryTrObService.GetCategoryById(
                new ReqByIdObj { id = req.CategoryId });

            if (category == null)
                throw new Exception("Category tidak ditemukan");

            if (req.Price < 0)
                throw new Exception("Harga tidak boleh negatif");

            if (req.Stock < 0)
                throw new Exception("Stock tidak boleh negatif");

            var newProduct = new Product
            {
                ProductName = req.ProductName,
                ProductCode = req.ProductCode,
                CategoryId = req.CategoryId,
                Stock = req.Stock,
                Price = req.Price
            };

            await repository.AddAsync(newProduct);
            await repository.SaveChangesAsync();

            return newProduct;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Product> EditProduct(ReqEditProductObj req)
        {
            ReqByCodeObj reqByCode = new ReqByCodeObj()
            {
                code = req.ProductCode,
            };

            var product = await iProductTrObService.GetProductByCode(reqByCode);

            if (product == null)
                throw new Exception("Product tidak ditemukan");


            var category = await iCategoryTrObService.GetCategoryById(
                new ReqByIdObj { id = req.CategoryId });

            if (category == null)
                throw new Exception("Category tidak ditemukan");

            product.ProductName = req.ProductName;
            product.ProductCode = req.ProductCode;
            product.Stock = req.Stock;
            product.Price = req.Price;
            product.CategoryId = req.CategoryId;

            await repository.SaveChangesAsync();

            return product;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteProduct(ReqDeleteProductObj Req)
        {
            ReqByCodeObj reqCode = new ReqByCodeObj()
            {
                code = Req.ProductCode,
            };

            Product product = iProductTrObService.GetProductByCode(reqCode).Result;

            if (product == null)
            {
                throw new Exception("Product tidak terdaftar");
            }
            repository.Remove(product);
            await repository.SaveChangesAsync();

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResProductObj> GetProductByProductCode(ReqByCodeObj req)
        {
            if (string.IsNullOrWhiteSpace(req.code))
                throw new Exception("Product code tidak boleh kosong");

            Product product = await iProductTrObService.GetProductByCode(req);

            if (product == null)
            {
                throw new Exception($"Product code {req.code} tidak ditemukan");
            }

            return new ResProductObj
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Stock = product.Stock,
                Price = product.Price
            };

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResProductListObj> GetProductGridById(ReqByIdObj req)
        {
            if (req.id == null)
                throw new Exception("Product id tidak boleh kosong");

            ResProductListObj products = await iProductTrObService.GetProductGridById(req);

            if (products == null || products.ListProductsObj == null || !products.ListProductsObj.Any())
            {
                throw new Exception("Product id tidak ditemukan");
            }

            return products;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task<ResProductObj> GetProductById(ReqByIdObj req)
        {
            if (req.id == null)
                throw new Exception("Product id tidak boleh kosong");

            ResProductObj product = await iProductTrObService.GetProductById(req);

            if (product == null)
            {
                throw new Exception($"Product id tidak ditemukan");
            }

            return new ResProductObj
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                Stock = product.Stock,
                Price = product.Price
            };

        }
        public async Task<ResProductListObj> GetListProductByCategoryId(ReqByIdObj req)
        {
            var category = await iCategoryTrObService.GetCategoryById(req);

            if (category == null)
                throw new Exception("Category tidak ditemukan");

            return await iProductTrObService.GetProductsByCategoryId(req);
        }

    }
}
