using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.book;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response;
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
        Task DeleteBook(ReqByIdObj req);
        Task<Book> GetBookByBookId(ReqByIdObj req);
        Task<List<ResBookTitleObj>> GetAllBookTitle();
    }
}
