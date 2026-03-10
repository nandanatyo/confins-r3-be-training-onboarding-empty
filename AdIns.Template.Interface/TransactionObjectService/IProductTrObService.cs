using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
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
        Task<ResProductObj> GetProductById(ReqByIdObj Req);
        Task<Product> GetProductByName(ReqByNameObj Req);
        Task<Product> GetProductByCode(ReqByCodeObj Req);

        Task<ResProductListObj> GetProductsByCategoryId(ReqByIdObj Req);

        Task<ResListProductByCategoryID> GetAllProducts();

        Task<ResProductListObj> GetProductGridById(ReqByIdObj req);

    }
}
