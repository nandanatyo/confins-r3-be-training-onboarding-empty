using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class CategoryTrObjService : BaseService, ICategoryTrObjService
    {
        private readonly TemplateContext context;

        public CategoryTrObjService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor) : base(_iHttpContextAccessor)
        {
            this.context = _context;
        }

        public async Task<ResCategoryObj> GetCategoryById(ReqByIdObj request)
        {
            Category category = context.Category.Where(a => a.CategoryId == request.Id).AsNoTracking().FirstOrDefaultAsync().Result;
            
            ResCategoryObj response = new ResCategoryObj();
            response.CategoryId = category.CategoryId;
            response.CategoryName = category.CategoryName;
            response.IsParent = category.IsParent;
            response.ParentId = category.ParentId;

            return response;
        }

        public async Task<Category> GetCategoryByName(ReqByNameObj request)
        {
            Category response = context.Category.Where(a => a.CategoryName == request.Name).FirstOrDefaultAsync().Result;
            return response;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj response = new ResCategoryListObj();
            response.ListCategory = (from a in context.Category
                                     select new ResCategoryObj
                                     {
                                         CategoryId = a.CategoryId,
                                         CategoryName = a.CategoryName,
                                         IsParent = a.IsParent,
                                         ParentId = a.ParentId
                                     }).ToList();

            return response;
        }
    }
}