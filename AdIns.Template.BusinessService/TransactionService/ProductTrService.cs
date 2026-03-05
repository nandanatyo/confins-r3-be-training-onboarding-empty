using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response.product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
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
        private ICategoryTrService iCategoryTrService;
        private ICategoryTrObService iCategoryTrObService;
        private IProductTrObService iProductTrObService;

        public ProductTrService(
            TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICategoryTrObService iCategoryTrObService,
            IProductTrObService productTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iProductTrObService = productTrObService;
            this.iCategoryTrObService = iCategoryTrObService;
        }

        public async Task AddEditProduct(ReqAddEditProductObj req)
        {
            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                code = req.ProductCode
            };

            Product currentProduct = iProductTrObService.GetProductByProductCode
                (reqByCodeObj).Result;

            //validasi category
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.CategoryId,
            };
            Category categoryIsExist = iCategoryTrObService.GetCategoryById(reqByIdObj).Result;

            //Bisnis logic

            if(categoryIsExist == null)
            {
                string[] err = { "categoryId " +  req.CategoryId };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
            }

            if(currentProduct != null)
            {
                currentProduct.CategoryId = req.CategoryId;
                currentProduct.ProductName = req.ProductName;
            }
            {
                //insert
                Product newProduct = new Product()
                {
                    ProductName = req.ProductName,
                    ProductCode = req.ProductCode,
                    price = req.Price,
                    Stock = req.Stock,
                    CategoryId = req.CategoryId
                };
                await repository.AddAsync(newProduct);
            }
            await repository.SaveChangesAsync();
            
        }

    }
}
