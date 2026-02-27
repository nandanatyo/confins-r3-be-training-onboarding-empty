using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Product;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObjService
    {
        Task<ResProductObj> GetProductById(ReqByIdObj request);
        Task<Product> GetProductByName(ReqByNameObj request);
        Task<ResProductListObj> GetAllProduct();
    }
}
