using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Foundation.DTO.Request.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Category;
using ReqByIdObj = AdIns.Template.DTO.Request.general.ReqByIdObj;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface ICategoryTrObService
    {

        Task<Category> GetCategoryById(ReqByIdObj req);

        Task<Category> GetCategoryByName(ReqByNameObj req);

        Task<ResCategoryListObj> GetAllCategories();
    }
}
