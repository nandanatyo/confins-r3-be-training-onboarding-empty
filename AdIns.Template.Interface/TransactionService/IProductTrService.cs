using AdIns.Template.DTO.Request.General;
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
        Task AddProduct(ReqAddEditProductObj request);
        Task EditProduct(ReqAddEditProductObj request);

        Task DeleteProduct(ReqByCodeObj request);
    }
}
