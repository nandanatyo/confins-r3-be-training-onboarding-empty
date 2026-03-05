using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public class CategoryTrObService : BaseService, ICategoryTrObService
    {
        private readonly TemplateContext context;

        public CategoryTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor
        ) : base(httpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Category> GetCategoryById(ReqByIdObj req)
        {
            Category category = await context.Category
                .Where(x => x.CategoryId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (category == null)
                return null;

            return category;
        }

        public async Task<Category> GetCategoryByName(ReqByNameObj req)
        {
            Category category = await context.Category
                .Where(x => x.CategoryName == req.Name)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return category;
        }

        public async Task<ResCategoryListObj> GetAllCategories()
        {
            ResCategoryListObj res = new ResCategoryListObj();

            res.ListCategoryobj = await context.Category
                .Select(c => new ResCategoryObj
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    IsParent = c.IsParent,
                    ParentId = c.ParentId
                })
                .ToListAsync();

            return res;
        }
        public async Task<ResListProductByCategoryID> GetAllProducts()
        {
            ResListProductByCategoryID response = new ResListProductByCategoryID();

            var data = await context.Products.ToListAsync();

            return response;
        }
    }
}