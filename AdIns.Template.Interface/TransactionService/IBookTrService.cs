using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.Book;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<ResBookObj> AddBook(ReqAddBookObj req);
    }
}