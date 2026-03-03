using AdIns.Core.Service;
using AdIns.DataModel.Approval;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using ReqByIdObj = AdIns.Template.DTO.Request.general.ReqByIdObj;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CategoryTrObService: BaseService, ICategoryTrObService
    {
        private readonly TemplateContext context;

        public CategoryTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccesor): base(iHttpContextAccesor)
        {
            this.context = context;
        }
        public async Task<Category> GetCategoryById(ReqByIdObj req)
        {
            Category category = context.Category.Where(x=>x.CategoryID == req.id)
                .AsNoTracking().FirstOrDefaultAsync().Result;
           
            return category;
        }

        public async Task<Category> GetCategoryByName (ReqByNameObj req)
        {
            Category category = context.Category.Where (x=>x.CategoryName==req.name).FirstOrDefaultAsync().Result;
            return category;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new ResCategoryListObj();

            res.ListCategoryObj = (from c in context.Category
                                   select new ResCategoryObj
                                   {
                                       CategoryId = c.CategoryID,
                                       CategoryName = c.CategoryName,
                                       IsParent = c.IsParent,
                                       ParentId = c.ParentId
                                   }).ToList();
            return res;
        }
    }
}
