using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IBookTrService
    {
        Task<ResponseSuccessObj> AddEditBook(ReqAddEditBookObj req);
        Task<ResponseSuccessObj> DeleteBook(ReqByIdObj req);
    }
}
