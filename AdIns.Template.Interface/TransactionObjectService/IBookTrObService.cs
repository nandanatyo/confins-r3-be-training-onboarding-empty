using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<ResBookObj> GetBookObjByBookId(ReqByIdObj req);
        Task<Book> GetBookEntById(ReqByIdObj req);
        Task<ResBookObj> GetBookByBookTitleAndAuthor(string title, string author);
    }
}
