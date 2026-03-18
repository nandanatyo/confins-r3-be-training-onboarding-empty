using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICategoryTrObService
    {
        Task<ResCategoryObj> GetCategoryById(ReqByIdObj request);
        Task<Category> GetCategoryByName(ReqByNameObj request);
        Task<ResCategoryListObj> GetAllCategories();
    }
}
