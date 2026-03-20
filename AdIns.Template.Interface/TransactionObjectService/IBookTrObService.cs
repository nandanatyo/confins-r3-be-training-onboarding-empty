using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.Book;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<ResBookObj> GetBookByBookId(long bookId);
        Task<ResListBookObj> GetAllBooks();
    }
}