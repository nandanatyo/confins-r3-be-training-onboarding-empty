using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
        TemplateContext context;
        public BookTrObService(TemplateContext context, 
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<ResBookObj>> GetAllBooks()
        {
            var books = await context.Book
                .AsNoTracking()
                .Select(book => new ResBookObj
                {
                    BookId = book.BookId,
                    BookTitle = book.BookTitle,
                    BookAuthorName = book.BookAuthorName,
                    BookCategory = book.BookCategory,
                    BookPublisher = book.BookPublisher,
                    StockAvailable = book.StockAvailable,
                    PublishDate = book.PublishDate
                })
                .ToListAsync();

            return books;
        }

        public async Task<Book> GetBookByBookId(ReqByIdObj request)
        {
            Book book = await context.Book.Where(x => x.BookId == request.Id)
                .FirstOrDefaultAsync();

            if (book == null) return null;

            return book;
        }

        public async Task<ResBookObj> GetBookByBookIdDisplay(ReqByIdObj request)
        {
            Book book = await context.Book.Where(x => x.BookId == request.Id)
                .FirstOrDefaultAsync();

            if (book == null) return null;

            return new ResBookObj
            {
                BookId = book.BookId,
                BookTitle = book.BookTitle,
                BookAuthorName = book.BookAuthorName,
                BookCategory = book.BookCategory,
                BookPublisher = book.BookPublisher,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate
            };
        }

        public async Task<Book> GetBookByBookTitle(ReqByTitleObj request)
        {
            Book book = await context.Book.Where(x => x.BookTitle == request.Title)
                .FirstOrDefaultAsync();

            if (book == null) return null;

            return book;
        }
        public async Task<ResBookObj> GetBookByBookTitleDisplay(ReqByTitleObj request)
        {
            Book book = await context.Book.Where(x => x.BookTitle == request.Title)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (book == null) return null;

            return new ResBookObj
            {
                BookId = book.BookId,
                BookTitle = book.BookTitle,
                BookAuthorName = book.BookAuthorName,
                BookCategory = book.BookCategory,
                BookPublisher = book.BookPublisher,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate
            };
        }

        public async Task<bool> IsBookDuplicate(ReqCheckBookDuplicateObj request)
        {
            return await context.Book.AnyAsync(x =>
                x.BookTitle == request.Title &&
                x.BookAuthorName == request.BookAuthorName &&
                x.BookId != request.BookId);
        }
    }
}
