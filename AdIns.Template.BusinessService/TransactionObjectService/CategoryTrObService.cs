using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CategoryTrObService : BaseService, ICategoryTrObService
    {
        private readonly TemplateContext context;

        public CategoryTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new()
            {
                ListCategoryObj = (from c in context.Category
                                   select new ResCategoryObj
                                   {
                                       CategoryId = c.CategoryId,
                                       CategoryName = c.CategoryName,
                                       IsParent = c.IsParent,
                                       ParentId = c.ParentId,
                                   }).ToList()
            };
            return res;
        }

        public async Task<ResCategoryObj> GetCategoryById(ReqByIdObj request)
        {
            Category category = await context.Category.Where(x => x.CategoryId == request.Id)
                .AsNoTracking().FirstOrDefaultAsync();

            if(category == null)
            {
                return null;
            }

            ResCategoryObj res = new()
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                IsParent = category.IsParent,
                ParentId = category.ParentId
            };

            return res;
        }

        public async Task<Category> GetCategoryByName(ReqByNameObj request)
        {
            Category category = context.Category.Where(x => x.CategoryName == request.Name)
                .FirstOrDefaultAsync().Result;

            return category;
        }
    }
}
