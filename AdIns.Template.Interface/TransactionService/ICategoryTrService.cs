using System;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Category;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICategoryTrService
    {
        Task AddCategory(ReqAddCategoryObj request);
    }
}