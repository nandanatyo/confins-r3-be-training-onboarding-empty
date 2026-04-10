using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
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

        public CategoryTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, ICategoryTrObService iCategoryTrObService, IHttpContextAccessor iHttpContextAccessor)
        : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditCategory(ReqAddEditCategoryObj req)
        {
            // Check duplicate name
            Category category = await context.Category
                .FirstOrDefaultAsync(x => x.CategoryName == req.CategoryName);

            if (category != null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.DUPL_CATEGORY_NAME,
                    new[] { req.CategoryName });
            }

            Category parentCategory = null;

            if (req.ParentId != null)
            {
                parentCategory = await context.Category
                    .FirstOrDefaultAsync(x => x.CategoryId == req.ParentId);

                if (parentCategory == null)
                {
                    throw new AdInsCustomException(
                        ExceptionConstant.CATEGORY_NOT_FOUND,
                        new[] { req.ParentId.ToString() });
                }
            }

            var newCategory = new Category()
            {
                CategoryName = req.CategoryName,
                ParentId = req.ParentId,
                IsParent = false // default, will adjust below
            };

            await repository.AddAsync(newCategory);

            // Update parent if exists
            if (parentCategory != null)
            {
                parentCategory.IsParent = true;
            }

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteCategory(ReqByIdObj req)
        {
            Category category = iCategoryTrObService.GetCategoryByCategoryId(req).Result;
            if (category == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CATEGORY_NOT_FOUND, new[]
                { req.id }.ToString());
            }

            repository.Remove(category);
            await repository.SaveChangesAsync();
        }
    }
}
