using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<Book> AddBook(ReqAddBookObj req);
        Task<Book> EditBook(ReqBookObj req);
        Task<bool> DeleteBook(ReqByIdObj req);
    }
}
