using AdIns.Template.DTO.Request.Category;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICategoryTrService
    {
        Task AddCategory(ReqAddCategoryObj request);
 
    }
}