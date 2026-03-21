using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<Book> GetBookByTitleAndAuthor(ReqByTitleAndAuthorObj req);

        Task<Book> GetBookById(ReqByIdObj req);


    }
}
