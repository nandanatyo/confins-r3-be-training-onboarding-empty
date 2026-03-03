using System;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataAccess.Repository;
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

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CategoryTrService : BaseService, ICategoryTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly ICategoryTrObjService iCategoryTrObjService;

        public CategoryTrService(TemplateContext _context, IHttpContextAccessor _iHttpContextAccessor,
            Func<BaseDbContext, IRepository> _repository, ICategoryTrObjService _iCategoryTrObjService) : base(_iHttpContextAccessor)
        {
            this.context = _context;
            this.repository = _repository(_context);
            this.iCategoryTrObjService = _iCategoryTrObjService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddCategory(ReqAddCategoryObj request)
        {
            ReqByNameObj mRequest = new ReqByNameObj()
            {
                Name = request.CategoryName
            };

            Category currCategory = iCategoryTrObjService.GetCategoryByName(mRequest).Result;
            if (currCategory != null)
            {
                // Throw
            }

            // Penjagaan IS_PARENT
            if (request.IsParent == false)
            {
                ReqByIdObj reqByIdObj = new ReqByIdObj()
                {
                    Id = (long) request.ParentId
                };

                ResCategoryObj resCategoryObj = await iCategoryTrObjService.GetCategoryById(reqByIdObj);

                if (resCategoryObj != null)
                {
                    // Throw
                }
            }

            Category newCategory = new Category()
            {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent,
                ParentId = request.ParentId
            };

            try
            {
                await repository.AddAsync(newCategory);
                await repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception(e.InnerException.ToString());
            }
        }
    }
}

