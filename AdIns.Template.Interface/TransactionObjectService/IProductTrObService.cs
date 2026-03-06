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
        Task<Product> GetProductByName(ReqByNameObj req);
        //Task<ResCategoryListObj> GetAllProduct();
        Task<ResProductObj> GetProductByProductCode(ReqByCodeObj req);


        Task<Product> GetProductByCodeForEdit(ReqByCodeObj req);

    
        Task<ResListProductByCategoryID> GetAllProducts();



    }
}
