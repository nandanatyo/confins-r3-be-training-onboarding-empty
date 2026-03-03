
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IProductTrObService
    {
        Task<Product> GetProductByProductCode(ReqByCodeObj req);
    }
}