using System;
using System.Collections.Generic;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CategoryTrService : BaseService, ICategoryTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly ICategoryTrObService iCategoryTrObService;
        
        public CategoryTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICategoryTrObService iCategoryTrObService): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategory(ReqAddCategoryObj request)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = request.CategoryName
            };
            Category currentCategory = iCategoryTrObService.GetCategoryByName(req).Result;
            if (currentCategory != null)
            {
                // THROW ERROR

            }
            
            if (request.IsParent == false)
            {
                ReqByIdObj reqById = new ReqByIdObj()
                {
                    id = request.ParentId
                };
                ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqById);
                if (categoryObj == null)
                {
                    // THROW ERROR
                }
            }

            Category newCategory = new Category()
            {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent,
            };
            if(request.IsParent == false)
            {
                newCategory.ParentId = request.ParentId;
            }

            try
            {
                await repository.AddAsync(newCategory);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());  
            }

            
        }
    }
}
