using AdIns.Template.DTO.Request.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task AddEditBook (ReqAddEditBookObj request);
        Task DeleteBook(ReqDeleteBookObj request);
    }
}
