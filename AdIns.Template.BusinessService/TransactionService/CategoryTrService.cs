using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Service.QueryService;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Http;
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
        public CategoryTrService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public Task AddCategory(ReqAddCategoryObj request)
        {
            throw new NotImplementedException();
        }
    }
}
