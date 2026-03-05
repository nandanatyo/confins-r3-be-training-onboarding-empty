using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Product;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IProductTrService
    {
        Task AddEditProduct(ReqAddProductObj req);
        //Task AddProduct(ReqAddProductObj req);
        //Task AddProduct(ReqAddProductObj req);
        //Task DeleteProduct(ReqDeleteProductObj req);
        //Task EditProduct(ReqEditProductObj req);
    }
}