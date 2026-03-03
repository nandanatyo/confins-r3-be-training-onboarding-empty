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
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CategoryTrService : BaseService, ICategoryTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ICategoryTrObService iCategoryTrObService;

        public CategoryTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ICategoryTrObService iCategoryTrObService
        ) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iCategoryTrObService = iCategoryTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategory(ReqAddCategoryObj request)
        {
            if (request == null)
                throw new Exception("Request body is null");

            if (string.IsNullOrWhiteSpace(request.CategoryName))
                throw new Exception("Category name cannot be empty");

            ReqByNameObj reqByName = new ReqByNameObj
            {
                Name = request.CategoryName
            };

            Category currentCategory = await iCategoryTrObService.GetCategoryByName(reqByName);

            if (currentCategory != null)
                throw new Exception("Category already exists");

            if (!request.IsParent)
            {
                if (!request.ParentId.HasValue)
                    throw new Exception("ParentId is required");

                ReqByIdObj reqById = new ReqByIdObj
                {
                    Id = request.ParentId.Value
                };

                Category parentCategory = await iCategoryTrObService.GetCategoryById(reqById);

                if (parentCategory == null)
                    throw new Exception("Parent category not found");
            }

            Category newCategory = new Category
            {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent,
                ParentId = request.IsParent ? null : request.ParentId
            };

            await repository.AddAsync(newCategory);
            await repository.SaveChangesAsync();
        }

    
    }
}