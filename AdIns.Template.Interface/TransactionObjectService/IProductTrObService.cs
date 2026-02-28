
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
        Task<ResProductObj> GetProductByProductId(ReqByIdObj req);
        Task<Product> GetProductByProductCode(ReqByCodeObj req);

        Task<ResProductListObj> GetAllProducts();

        Task<ResProductListObj> GetListProductsByCategoryId(ReqByIdObj req);


    }
}
