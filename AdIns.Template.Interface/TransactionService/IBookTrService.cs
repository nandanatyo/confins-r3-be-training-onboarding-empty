using AdIns.Template.DTO.Req.Book;
using AdIns.Template.DTO.Req.Generic;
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
