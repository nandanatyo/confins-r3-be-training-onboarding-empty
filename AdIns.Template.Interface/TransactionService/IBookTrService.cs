using AdIns.Template.DTO.Request.book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task AddBook(ReqAddBookObj req);
        Task EditBook(ReqEditBookObj req);
        Task DeleteBook(ReqDeleteBookObj req);
    }
}
