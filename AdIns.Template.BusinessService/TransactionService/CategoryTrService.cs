using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
        private readonly IRepository repository;
        private readonly ICategoryTrObService iCategoryTrObService;

        public CategoryTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext,
            IRepository> repository,
            ICategoryTrObService iCategoryTrObService)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategory(ReqAddCategoryObj Req)
        {
            ReqByNameObj req = new ReqByNameObj()
            {
                name = Req.CategoryName
            };

            Category currentCategory = iCategoryTrObService.GetCategoryByName(req).Result;

            if (currentCategory != null)
            {
                // throw error
            }

            if (Req.IsParent == false)
            {
                ReqByIdObj reqById = new ReqByIdObj()
                {
                    id = Req.ParentId
                };

                ResCategoryObj categoryObj = await iCategoryTrObService.GetCategoryById(reqById);

                if (categoryObj != null)
                {
                    // throw error
                }

            }

            Category newCategory = new Category()
            {
                CategoryName = Req.CategoryName,
                IsParent = Req.IsParent,
            };

            if (Req.IsParent == false)
            {
                newCategory.ParentId = Req.ParentId;
            }

            try
            {
                await repository.AddAsync(newCategory);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex) {
                throw new Exception(ex.InnerException.ToString());
            }
        }


    }
}
