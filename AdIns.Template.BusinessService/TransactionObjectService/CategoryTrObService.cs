using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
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

        public async Task<ResListCategoryObj> GetAllCategoryList()
        {
            ResListCategoryObj res = new ResListCategoryObj();
            res.ListCategory = (from c in context.Category
                               select new CategoryObj
                               {
                                   CategoryId = c.CategoryId,
                                   CategoryName = c.CategoryName,
                                   IsParent = c.IsParent,
                                   ParentId = c.ParentId,
                               }).AsNoTracking().ToList();
            return res;
        }

        public async Task<Category> GetCategoryByCategoryId(ReqByIdObj req)
        {
            var result = context.Category.Where(x => x.CategoryId == req.id)
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.CATEGORY_NOT_FOUND,
                    new[] { req.id.ToString() });
            }

            return await Task.FromResult(result);
        }

        public async Task<Category> GetCategoryByCategoryName(ReqByNameObj req)
        {
            var result = context.Category.Where(x => x.CategoryName == req.Name)
                .FirstOrDefaultAsync()
                .Result;

            if (result == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.CATEGORY_NAME_NOT_FOUND,
                    new[] { req.Name });
            }

            return await Task.FromResult(result);
        }

        public async Task<ResListCategoryObj> GetCategoryListByParentId(ReqByIdObj req)
        {
            ResListCategoryObj res = new ResListCategoryObj();
            res.ListCategory = (from c in context.Category
                                where c.ParentId == req.id
                                select new CategoryObj
                                {
                                    CategoryId = c.CategoryId,
                                    CategoryName = c.CategoryName,
                                    IsParent = c.IsParent,
                                    ParentId = c.ParentId,
                                }).AsNoTracking().ToList();
            return res;
        }
    }
}
