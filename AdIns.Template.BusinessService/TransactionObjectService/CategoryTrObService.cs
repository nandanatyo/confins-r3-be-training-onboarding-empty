using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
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

        public CategoryTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Category> GetCategoryByCategoryId(ReqByIdObj req)
        {
            Category category = context.Category.Where(x => x.CategoryId == req.Id).AsNoTracking().FirstOrDefaultAsync().Result;

            return category;
        }

        public async Task<Category> GetCategoryByCategoryName(ReqByNameObj req)
        {
            Category category = context.Category.Where(x => x.CategoryName == req.Name).FirstOrDefaultAsync().Result;

            return category;
        }

        public async Task<ResListCategoryByCategoryIdObj> GetAllCategories()
        {
            ResListCategoryByCategoryIdObj res = new ResListCategoryByCategoryIdObj();

            res.ListCategoryByCategoryIdObj = (from c in context.Category
                                              select new CategoryObj
                                              {
                                                  CategoryId = c.CategoryId,
                                                  CategoryName = c.CategoryName,
                                                  IsParent = c.IsParent,
                                                  ParentId = c.ParentId,
                                              }).ToList();

            return res;
        }


    }
}
