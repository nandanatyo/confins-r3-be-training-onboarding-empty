using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Product;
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
        Task<ResProductObj> AddProduct(ReqAddProductObj request);
        Task DeleteProduct(ReqByIdObj request);
        Task EditProduct(ReqEditProductObj request);
    }
}
