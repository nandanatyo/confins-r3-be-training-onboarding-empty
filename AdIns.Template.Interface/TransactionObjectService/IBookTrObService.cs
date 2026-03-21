using AdIns.Template.DataModel.Entities;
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
        Task<Book> GetBookByBookId(ReqByIdObj request);
        Task<ResBookObj> GetBookByBookIdDisplay(ReqByIdObj request);
        Task<Book> GetBookByBookTitle(ReqByTitleObj request);
        Task<ResBookObj> GetBookByBookTitleDisplay(ReqByTitleObj request);
        Task<bool> IsBookDuplicate(ReqCheckBookDuplicateObj request);
        Task<List<ResBookObj>> GetAllBooks();
    }
}
