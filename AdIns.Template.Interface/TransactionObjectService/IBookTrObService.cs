using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<Book> GetBookById(ReqByIdObj Req);
        Task<ResListBook> GetAllBooks();
        Task<bool> IsBookExist(string title, string author);

        Task<bool> IsBookExistForUpdate(long bookId, string title, string author);

        Task<ResBook> GetBookByBookId(ReqByIdObj Req);
    }
}
