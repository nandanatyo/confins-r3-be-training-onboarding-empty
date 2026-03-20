using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.Book;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<ResBookObj> AddBook(ReqAddBookObj req);
        Task<ResBookObj> EditBook(ReqEditBookObj req);
        Task DeleteBook(ReqGetByIdObj req);
    }
}