using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class BookTrObService : BaseService, IBookTrObService
    {
        private readonly TemplateContext context;

        public BookTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResListBook> GetAllBooks()
        {
            var books = await context.Book.ToListAsync();

            return new ResListBook
            {
                ListBookObj = books.Select(book => new ResBook
                {
                    BookId = book.BookId,
                    BookTitle = book.BookTitle,
                    BookAuthorName = book.BookAuthorName,
                    BookPublisher = book.BookPublisher,
                    BookCategory = book.BookCategory,
                    StockAvailable = book.StockAvailable,
                    PublishDate = book.PublishDate
                }).ToList()
            };
        }

        public async Task<Book> GetBookById(ReqByIdObj Req)
        {
            var book = await context.Book
                .FirstOrDefaultAsync(x => x.BookId == Req.id);

            return book;
        }
        public async Task<ResBook> GetBookByBookId(ReqByIdObj Req)
        {
            return await context.Book
                  .Where(x => x.BookId == Req.id)
                  .Select(x => new ResBook
                  {
                      BookId = x.BookId,
                      BookTitle = x.BookTitle,
                      BookAuthorName = x.BookAuthorName,
                      BookPublisher = x.BookPublisher,
                      BookCategory = x.BookCategory,
                      StockAvailable = x.StockAvailable,
                      PublishDate = x.PublishDate
                  })
                  .FirstOrDefaultAsync();
        }

        public async Task<bool> IsBookExist(string title, string author)
        {
            return await context.Book
                .AnyAsync(x => x.BookTitle == title &&
                               x.BookAuthorName == author);
        }

        public async Task<bool> IsBookExistForUpdate(long bookId, string title, string author)
        {
            return await context.Book
                .AnyAsync(x => x.BookId != bookId &&
                               x.BookTitle == title &&
                               x.BookAuthorName == author);
        }
    }
}