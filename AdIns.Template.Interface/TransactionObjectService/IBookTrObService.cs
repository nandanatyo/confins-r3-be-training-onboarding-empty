using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<Book> GetBookByBookId(ReqByIdObj req);
        Task<Book> GetBookByBookTitle(ReqByNameObj req);
        Task<ResListBookObj> GetAllBooks();
    }
}
