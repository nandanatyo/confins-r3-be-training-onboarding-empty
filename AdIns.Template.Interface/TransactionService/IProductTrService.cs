using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task AddProduct(ReqAddProductObj request);
        Task EditProduct(ReqEditProductObj request);
        Task DeleteProduct(ReqDeleteProductObj request);
        Task<Product> GetProductByCode(ReqGetProductByCodeObj request);
    }
}
