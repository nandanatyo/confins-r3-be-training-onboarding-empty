using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICategoryTrObService
    {
        Task<ResCategoryObj> GetCategoryById(ReqByIdObj req);
        Task<Category> GetCategoryByName(ReqByNameObj req);
        Task<ResCategoryListObj> GetAllCategories();
        Task<ResCategoryListObj> GetAllCategoriesByCategoryId(ReqByIdObj req);
    }
}
