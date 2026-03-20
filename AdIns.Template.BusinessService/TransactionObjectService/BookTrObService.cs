using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Book;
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

        public BookTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Book> GetBookById(ReqByIdObj req)
        {
            Book book = context.Book.Where(x => x.BookId == req.Id).FirstOrDefaultAsync().Result;
            return book;
        }

        public async Task<Book> GetBookByName(ReqByNameObj req)
        {
            Book book = context.Book.Where(x => x.BookTitle == req.Name).FirstOrDefaultAsync().Result;
            return book;
        }

        public async Task<Book> GetBookByAuthorName(ReqByNameObj req)
        {
            Book book = context.Book.Where(x => x.BookAuthorName == req.Name).FirstOrDefaultAsync().Result;
            return book;
        }

        public async Task<Book> GetBookByTitleAndAuthor(ReqByTitleAndAuthorObj req)
        {
            Book book = context.Book.Where(x => x.BookTitle == req.BookTitle && x.BookAuthorName == req.BookAuthorName).FirstOrDefaultAsync().Result;
            return book;
        }

        public async Task<ResBookObj> GetDetailBookByTitleAndAuthor(ReqByTitleAndAuthorObj req)
        {
            ResBookObj res = await (from b in context.Book
                                    where b.BookTitle == req.BookTitle
                                    && b.BookAuthorName == req.BookAuthorName
                                    select new ResBookObj
                                    {
                                        BookId = b.BookId,
                                        BookTitle = b.BookTitle,
                                        BookAuthorName = b.BookAuthorName,
                                        BookPublisher = b.BookPublisher,
                                        BookCategory = b.BookCategory,
                                        StockAvailable = b.StockAvailable,
                                        PublishDate = b.PublishDate
                                    }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResBookObj> GetDetailBookById(ReqByIdObj req)
        {
            ResBookObj res = await (from b in context.Book
                                    where b.BookId == req.Id
                                    select new ResBookObj
                                    {
                                        BookId = b.BookId,
                                        BookTitle = b.BookTitle,
                                        BookAuthorName = b.BookAuthorName,
                                        BookPublisher = b.BookPublisher,
                                        BookCategory = b.BookCategory,
                                        StockAvailable = b.StockAvailable,
                                        PublishDate = b.PublishDate
                                    }).AsNoTracking().FirstOrDefaultAsync();

            return res;
        }

        public async Task<ResBookListObj> GetAllBookDatas()
        {
            ResBookListObj res = new ResBookListObj();
            res.ListBooks = await (from b in context.Book
                                   select new ResBookObj
                                   {
                                       BookId = b.BookId,
                                       BookTitle = b.BookTitle,
                                       BookAuthorName = b.BookAuthorName,
                                       BookPublisher = b.BookPublisher,
                                       BookCategory = b.BookCategory,
                                       StockAvailable = b.StockAvailable,
                                       PublishDate = b.PublishDate
                                   }).AsNoTracking().ToListAsync();

            return res;
        }
    }
}
