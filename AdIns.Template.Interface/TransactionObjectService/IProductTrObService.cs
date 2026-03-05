
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObService
    {
        Task<ProductObj> GetProductById(ReqByIdObj req);
        Task<ResListProductByCategoryID> GetAllProducts();
        Task <ProductObj>GetProductByProductCode(ReqByCodeObj reqProductByCode);
        Task<Product> GetProductByCode(ReqAddProductObj req);
    }
}