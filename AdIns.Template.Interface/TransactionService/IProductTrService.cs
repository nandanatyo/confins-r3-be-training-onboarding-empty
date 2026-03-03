using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task<Product> AddProduct(ReqAddProductObj request);
        Task<Product> EditProduct(ReqEditProductObj request);
        Task DeleteProduct(ReqDeleteProductObj request);

        Task<ResProductObj> GetProductByProductCode(ReqByCodeObj request);

        Task<ResProductListObj> GetListProductByCategoryId(ReqByIdObj request);
    }
}
