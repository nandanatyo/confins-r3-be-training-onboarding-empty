using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class BookTrObService : BaseService, IBookTrObService
    {
        private readonly TemplateContext context;
        public BookTrObService(TemplateContext context, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
        }

        public async Task<ResBookObj> GetBookByBookTitleAndAuthor(string title, string author)
        {
            ResBookObj res = await context.Book.Where(x => x.BookAuthorName == author && x.BookTitle == title).AsNoTracking()
                .Select(x => new ResBookObj
                {
                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    BookAuthorName = x.BookAuthorName,
                    BookPublisher = x.BookPublisher,
                    BookCategory = x.BookCategory,
                    StockAvailable = x.StockAvailable,
                    PublishDate = x.PublishDate,

                }).FirstOrDefaultAsync();
            return res;
        }

        public async Task<Book> GetBookEntById(ReqByIdObj req)
        {
            Book book = await context.Book.Where(x => x.BookId == req.Id).FirstOrDefaultAsync();
            return book;
        }

        public async Task<ResBookObj> GetBookObjByBookId(ReqByIdObj req)
        {
            ResBookObj res = await context.Book.Where(x => x.BookId == req.Id).AsNoTracking()
               .Select(x => new ResBookObj
               {
                   BookId = x.BookId,
                   BookTitle = x.BookTitle,
                   BookAuthorName = x.BookAuthorName,
                   BookPublisher = x.BookPublisher,
                   BookCategory = x.BookCategory,
                   StockAvailable = x.StockAvailable,
                   PublishDate = x.PublishDate,

               }).FirstOrDefaultAsync();
            return res;
        }
    }
}
