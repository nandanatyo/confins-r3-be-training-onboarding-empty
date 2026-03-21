using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Book;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IBookTrObService
    {
        Task<ResBookListObj> GetAllBook();
        Task<ResBookObj> GetBookById(ReqByIdObj req);
        Task<Book> GetById(ReqByIdObj req);
        Task<ResBookCategoryListObj> GetAllBookCategory();
        Task<ResBookListObj> GetBookByLoanNo(ReqByNoObj req);
        Task<ResDdlBookListObj> GetDdlBook();
        Task<bool> IsDuplicate(string title, string author, long? excludeId);
    }
}
