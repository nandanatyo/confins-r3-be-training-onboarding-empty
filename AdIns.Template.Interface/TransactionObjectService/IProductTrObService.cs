using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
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
        Task<Product> GetProductByIdEnt(ReqByIdObj req);
        Task<Product> GetProductByName(ReqByNameObj req);
        Task<Product> GetProductByCode(ReqByCodeObj req);
        Task<ResProductListObj> GetAllProductsByCategory(ReqGetProductListByCategoryObj req);
        Task<ResProductListObj> GetAllProducts();
        Task<ResListProductAndCategoryObj> GetAllProductAndCategoryList();
    }
}
