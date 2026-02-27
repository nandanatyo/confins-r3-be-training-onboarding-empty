using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICategoryTrObjService
    {
        Task<ResCategoryObj> GetCategoryById(ReqByIdObj request);
        Task<Category> GetCategoryByName(ReqByNameObj request);
        Task<ResCategoryListObj> GetAllCategories();
    }
}