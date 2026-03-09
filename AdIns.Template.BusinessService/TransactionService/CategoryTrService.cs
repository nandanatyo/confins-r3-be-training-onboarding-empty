using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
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

        public CategoryTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository, ICategoryTrObService iCategoryTrObService,IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditCategory(ReqAddEditCategoryObj req)
        {
            ReqByIdObj reqById = new ReqByIdObj() { Id = req.CategoryId };

            //Check apakah category exist
            Category category = await context.Categories.Where(x => x.CategoryId == req.CategoryId).FirstOrDefaultAsync();

            if(category == null)
            {
                //insert Category
                Category Kategory = new Category()
                {
                    CategoryName = req.CategoryName,
                    CategoryId = req.CategoryId,
                    IsParent = req.IsParent,
                    Parent_Id = req.ParentId,
                };
                await repository.AddAsync(Kategory);

            }
            else
            {
                //Edit Product
                category.CategoryId = req.CategoryId;
                category.CategoryName = req.CategoryName;
                category.IsParent = req.IsParent;
                category.Parent_Id = req.ParentId;
            }
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]  
        public async Task DeleteCategory(ReqByIdObj req)
        {
            
            Category category = iCategoryTrObService.GetCategoryByCategoryId(req).Result;
            if(category == null)
            {
                throw new AdInsCustomException(ExceptionConstant.CATEGORY_ID_NOT_FOUND, new[] {Convert.ToString(req.Id)});
            }
            repository.Remove(category);
            await repository.SaveChangesAsync();
        }

    }
}
