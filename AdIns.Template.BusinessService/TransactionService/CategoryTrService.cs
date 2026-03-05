using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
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
    public class CategoryTrService : BaseService, ICategoryTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICategoryTrObService iCategoryTrObService;
        public CategoryTrService(TemplateContext context,
            ICategoryTrObService iCategoryTrObService, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategory(ReqAddCategoryObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                Name = request.CategoryName,
            };

            Category currentCategory = iCategoryTrObService.GetCategoryByName(req).Result;
            if (currentCategory != null)
            {
                // THROW Error
                throw new Exception("Current category already exist");
            }

            if(!request.IsParent)
            {
                ReqByIdObj reqById = new ReqByIdObj() { Id = (long)request.ParentId };
                ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqById);
                if (categoryObj == null) {
                    // THROW Error
                    throw new Exception("Category for parent does not exist");
                }
            }

            Category newCategory = new Category() {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent
            };

            if(!request.IsParent)
            {
                newCategory.ParentId = request.ParentId;
            }

            try
            {
                await repository.AddAsync(newCategory);
                await repository.SaveChangesAsync();
            } catch (Exception ex) {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
