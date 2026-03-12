using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public CategoryTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResCategoryObj> GetCategoryById(ReqByIdObj req)
        {
            Category category = context.Category
                .Where(x => x.CategoryId == req.Id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            if (category != null) {
                ResCategoryObj res = new()
                {
                    CategoryId = category.CategoryId,
                    CategoryName = category.CategoryName,
                    ParentId = category.ParentId,
                    IsParent = category.IsParent,
                };
                return res;
            }
            return null;
        }

        public async Task<Category> GetCategoryByName(ReqByNameObj req)
        {
            Category category = context.Category
                .Where(x => x.CategoryName == req.Name)
                .AsNoTracking().FirstOrDefaultAsync().Result;
            return category != null ? category : null;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new()
            {
                ListResCategoryObj = (from c in context.Category
                                      where !c.IsParent
                                      select new ResCategoryObj()
                                      {
                                          CategoryId = c.CategoryId,
                                          CategoryName = c.CategoryName,
                                          IsParent = c.IsParent,
                                          ParentId = c.ParentId,
                                      }).ToList()
            };
            return res;
        }
    }
}
