using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<Book> GetBookById(ReqByIdObj req);
        Task<Book> GetBookByTitleAuthor(ReqByTitleAuthorObj req);
        Task<ResListBookObj> GetAllBook();
        Task<ResListBookObj> SearchBook(ReqSearchBookObj req);
    }
}
