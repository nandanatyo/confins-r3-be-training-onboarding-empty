using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Book;
using AdIns.Template.DTO.Res.Book;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<ResBook> AddBook(ReqAddBook request);
        Task<ResBook> EditBook(ReqEditBook request);
        Task DeleteBook(ReqByIdObj request);
        Task<ResListBook> GetAllBooks();
        Task<ResBook>GetBookByBookId(ReqByIdObj req);
    }
}
