using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICategoryTrObService
    {
        Task<ResCategoryObj> GetCategoryById(ReqByIdObj req);
        Task<Category> GetCategoryByName(ReqByNameObj req);
        Task<ResCategoryListObj> GetAllCategories();
    }
}
