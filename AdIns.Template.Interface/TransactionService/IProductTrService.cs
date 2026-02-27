using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Product;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task AddProduct(ReqAddProductObj request);
    }
}
