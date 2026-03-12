    using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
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
    public interface IProductTrObService
    {
        Task<ResProductObj> GetProductById(ReqByIdObj request);
        Task<Product> GetProductByName(ReqByNameObj request);
        Task<ResProductObj> GetProductByCode(ReqByCodeObj request);
        Task<Product> GetProductByIdNoTracking(ReqByIdObj request);
        Task<List<ResProductObj>> GetListProductByCategoryId(ReqByIdObj request);
        Task<ResListProductByCategoryID> GetAllProducts();
    }
}
