using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<Book> AddBook(ReqAddBookObj req);
        Task<Book> UpdBook(ReqUpdBookObj req);
        Task<Book> DelBook(ReqByTitleAndAuthorObj req);
    }
}
