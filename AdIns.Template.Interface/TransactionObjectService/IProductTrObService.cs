using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.DTO.Response.product;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObService
    {
        Task<Product> GetProductByName(ReqByNameObj req);
        //Task<ResProductListObj> GetAllProducts();
        Task<Product> GetProductByCode(ReqByCodeObj req);
        Task<Product> GetProductById(ReqByIdObj req);
        Task<ResListProductByCategoryID> GetAllProducts();
    }
}
