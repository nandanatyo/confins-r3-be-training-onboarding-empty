using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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

        public CategoryTrObService(TemplateContext context , IHttpContextAccessor iHttpContextAcessor) : base(iHttpContextAcessor)
        {
            this.context = context;
        }

        public async Task<Category> GetCategoryByCategoryId(ReqByIdObj req)
        {
            Category result =await context.Categories.Where(x => x.CategoryId == req.Id).FirstOrDefaultAsync();
            return await Task.FromResult(result);
        }

        

        
        
    }
}
