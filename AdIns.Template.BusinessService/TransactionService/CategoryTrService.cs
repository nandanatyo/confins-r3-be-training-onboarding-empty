using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query.Internal;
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
        public CategoryTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, ICategoryTrObService iCategoryTrObService) : base(iHttpContextAccessor)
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
                Name = request.CategoryName
            };

            Category isExist = iCategoryTrObService.GetCategoryByCategoryName(req).Result;

            if (isExist != null) 
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_NAME);
            }

            if (request.IsParent == false) 
            {
                ReqByIdObj reqParentId = new ReqByIdObj()
                {
                    Id = request.ParentId
                };

                Category parentExist = await iCategoryTrObService.GetCategoryByCategoryId(reqParentId);

                if (parentExist == null)
                {
                    string[] err = { "ParentID " + request.ParentId }; //Karena ada parameter {0}. Jika ada {1} ditambahkan koma saja
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
                }
            }

            Category newCategory = new Category()
            {
                CategoryName = request.CategoryName,
                IsParent = request.IsParent,
            };

            if (request.IsParent == false)
            {
                newCategory.ParentId = request.ParentId;
            }

            await repository.AddAsync(newCategory);
            try
            {
                await repository.AddAsync(newCategory);
                await repository.SaveChangesAsync(); //Harus di save klo gak kena rollback
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }

        }

    }
}
