using AdIns.Template.DTO.Request.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICategoryTrService
    {

        Task AddCategory(ReqAddCategoryObj request);
        
    }
}
