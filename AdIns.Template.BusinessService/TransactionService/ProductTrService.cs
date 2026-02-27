using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.General;
//using AdIns.Template.DTO.Response.Category;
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
        private TemplateContext context;
        private IRepository repository;
        //private readonly ICategoryTrObjService iCategoryTrObjService;
        private readonly IProductTrObjService iProductTrObjService;

        public ProductTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            //ICategoryTrObjService iCategoryTrObjService,
            IProductTrObjService iProductTrObjService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            //this.iCategoryTrObjService = iCategoryTrObjService;
            this.iProductTrObjService = iProductTrObjService;
        }


        [Decorate(typeof(TransactionHandler))]
        public async Task AddProduct(ReqAddProductObj request)
        {
            //ReqByIdObj reqCategoryId = new ReqByIdObj() { Id = request.CategoryId };
            //ResCategoryObj resCategory = iCategoryTrObjService.GetCategoryById(reqCategoryId).Result;

            Category category = context.Category.Where(a => a.CategoryId == request.CategoryId).FirstOrDefault();
            if(category == null)
            {
                throw new Exception("ADD PRODUCT ERROR: Category not exist");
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
    }
}
