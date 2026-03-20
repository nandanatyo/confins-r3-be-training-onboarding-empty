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
        Task<ResBookObj> GetDetailBookById(ReqByIdObj req);
        Task<Book> GetBookByName(ReqByNameObj req);
        Task<Book> GetBookByAuthorName(ReqByNameObj req);
        Task<Book> GetBookByTitleAndAuthor(ReqByTitleAndAuthorObj req);
        Task<ResBookObj> GetDetailBookByTitleAndAuthor(ReqByTitleAndAuthorObj req);
        Task<ResBookListObj> GetAllBookDatas();
    }
}
