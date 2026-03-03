using System.Threading.Tasks;

public interface IProductTrService
{
    Task AddProduct(ReqAddProductObj req);
    Task EditProduct(ReqEditProductObj req);
    Task DeleteProduct(ReqDeleteProductObj req);
}