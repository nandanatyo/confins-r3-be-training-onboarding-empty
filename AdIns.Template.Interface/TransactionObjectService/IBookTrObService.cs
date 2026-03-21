using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Book;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<ResBookObj> GetBookById(ReqByIdObj req);
        Task<ResGetAllBooksObj> GetAllBooks();
    }
}