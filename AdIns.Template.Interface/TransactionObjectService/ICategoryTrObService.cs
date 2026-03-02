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
        //ResObj --> buat proses display
        Task<ResCategoryObj> GetCategoryById(ReqByIdObj req);

        //Entities --> buat proses add
        Task<Category> GetCategoryByName(ReqByNameObj req);
        Task<ResCategoryListObj> GetAllCategories();
    }
}
