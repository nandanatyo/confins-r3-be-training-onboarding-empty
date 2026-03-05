using AdIns.Template.DTO.Request.general;
using AdIns.Template.DataModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.product;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObService
    {
        Task<Product> GetProductByProductCode(ReqByCodeObj req);

        Task<ResListProductByCategoryID> GetAllProducts();
    }
}
