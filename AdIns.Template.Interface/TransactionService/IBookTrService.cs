using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task AddBook(ReqAddEditBookObj req);
        Task EditBook(ReqAddEditBookObj req);
        Task DeleteBook(ReqByIdObj req);
    }
}
