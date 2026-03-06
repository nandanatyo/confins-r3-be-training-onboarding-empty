using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response;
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
        Task<Product> GetProductById(ReqByIdObj req);
        Task<Product> GetProductByCode(ReqByCodeObj req);
        Task<ResProductObj> GetProductByCodeMapped(ReqByCodeObj req);
        Task<ResProductListObj> GetListProductByCategoryId(ReqByIdObj req);
        Task<ResProductListObj> GetAllProduct();
    }
}
