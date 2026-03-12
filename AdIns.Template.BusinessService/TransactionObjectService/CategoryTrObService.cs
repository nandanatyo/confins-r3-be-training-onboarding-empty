using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;


namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CategoryTrObService : BaseService, ICategoryTrObService
    {
        private readonly TemplateContext context;
        public CategoryTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }
        public async Task<ResCategoryObj> GetCategoryById(ReqByIdObj req)
        {
            Category category = context.Category.Where(x=>x.CategoryId == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            ResCategoryObj res = new ResCategoryObj();
            res.CategoryId = category.CategoryId;
            res.CategoryName = category.CategoryName;
            res.IsParent = category.IsParent;
            res.ParentId = category.ParentId;

            return res;
        }

        public async Task<Category> GetCategoryByName(ReqByNameObj req)
        {
            Category category = context.Category.Where(x=>x.CategoryName == req.name)
                .FirstOrDefaultAsync().Result;
            return category;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new ResCategoryListObj();
            res.ListCategoryObj = (from c in context.Category
                                   select new ResCategoryObj
                                   {
                                       CategoryId = c.CategoryId,
                                       CategoryName = c.CategoryName,
                                       IsParent = c.IsParent,
                                       ParentId = c.ParentId
                                   }).ToList();
            return res;
        }

        public async Task<ResCategoryListObj> GetAllCategoriesByCategoryId(ReqByIdObj req)
        {
            ResCategoryListObj res = new ResCategoryListObj();
            res.ListCategoryObj = (from c in context.Category
                                   where c.CategoryId == req.id
                                   select new ResCategoryObj
                                   {
                                       CategoryId = c.CategoryId,
                                       CategoryName = c.CategoryName,
                                       IsParent = c.IsParent,
                                       ParentId = c.ParentId
                                   }).ToList();
            return res;
        }
    }
}
