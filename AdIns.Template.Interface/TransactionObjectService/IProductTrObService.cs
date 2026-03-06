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
    public interface IProductTrObService
    {
        Task<ResProductObj> GetProductById(ReqByIdObj req);
        Task<ResProductObj> GetProductByCode(ReqByCodeObj req);
        Task<ResProductListObj> GetAllProductData();
        Task<Product> GetProductByName(ReqByNameObj req);
        Task<ResProductListObj> GetAllProductsByCategoryId(ReqByIdObj req);
    }
}
