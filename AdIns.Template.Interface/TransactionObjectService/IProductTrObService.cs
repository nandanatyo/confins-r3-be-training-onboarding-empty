using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObService
    {
        Task<Product> GetProductByProductCode(string ProductCode);
        Task<Product> GetProductByProductId(long ProductId);
        Task<Product> GetProductByProductName(string ProductName);
        Task<ResListProductByCategoryID> GetAllProducts();
    }
}
