using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.refaddr;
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
        Task UpdProduct(ReqUpdProductObj request);
        Task DelProduct(ReqDelProductObj request);
    }
}
