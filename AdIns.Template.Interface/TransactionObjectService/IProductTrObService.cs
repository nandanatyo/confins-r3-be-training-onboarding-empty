using AdIns.Template.DataModel.Entities;
using System.Threading.Tasks;

public interface IProductTrObService
{
    Task<Product> GetById(long id);
    Task<Product> GetByCode(string code);
    Task<Product> GetByName(string name);
}