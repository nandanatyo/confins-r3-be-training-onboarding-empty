using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService, IBookTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public BookTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBookObj> AddBook(ReqAddBookObj req)
        {
            await ValidateBook(
                req.BookTitle,
                req.BookAuthor,
                req.BookPublisher,
                req.BookCategory,
                req.StockAvailable,
                req.PublishDate,
                null
            );

            Book book = new Book
            {
                BookTitle = req.BookTitle,
                BookAuthor = req.BookAuthor,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate
            };

            await repository.AddAsync(book);
            await repository.SaveChangesAsync();

            return await MapToResponse(book.BookId);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBookObj> EditBook(ReqEditBookObj req)
        {
            var book = await context.Books
                .FirstOrDefaultAsync(x => x.BookId == req.BookId);

            if (book == null)
                throw new AdInsCustomException("BOOK_NOT_FOUND");

            await ValidateBook(
                req.BookTitle,
                req.BookAuthor,
                req.BookPublisher,
                req.BookCategory,
                req.StockAvailable,
                req.PublishDate,
                req.BookId
            );

            book.BookTitle = req.BookTitle;
            book.BookAuthor = req.BookAuthor;
            book.BookPublisher = req.BookPublisher;
            book.BookCategory = req.BookCategory;
            book.StockAvailable = req.StockAvailable;
            book.PublishDate = req.PublishDate;

            await repository.SaveChangesAsync();

            return await MapToResponse(book.BookId);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqGetByIdObj req)
        {
            var book = await context.Books
                .FirstOrDefaultAsync(x => x.BookId == req.Id);

            if (book == null)
                throw new AdInsCustomException("BOOK_NOT_FOUND");

            repository.Remove(book);
            await repository.SaveChangesAsync();
        }

        private async Task ValidateBook(
            string bookTitle,
            string bookAuthor,
            string bookPublisher,
            string bookCategory,
            int stockAvailable,
            DateTime publishDate,
            long? editingId
        )
        {
            if (stockAvailable <= 0)
                throw new AdInsCustomException(ExceptionConstant.STOCK_EMPTY);

            if (publishDate > DateTime.UtcNow)
                throw new AdInsCustomException(ExceptionConstant.INVALID_DATE);

            var duplicate = await context.Books
                .FirstOrDefaultAsync(x =>
                    x.BookTitle == bookTitle &&
                    x.BookAuthor == bookAuthor);

            if (duplicate != null && duplicate.BookId != editingId)
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE_BOOK);
        }

        private async Task<ResBookObj> MapToResponse(long id)
        {
            return await context.Books
                .Where(x => x.BookId == id)
                .Select(x => new ResBookObj
                {
                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    BookAuthor = x.BookAuthor,
                    BookPublisher = x.BookPublisher,
                    BookCategory = x.BookCategory,
                    StockAvailable = x.StockAvailable,
                    PublishDate = x.PublishDate
                })
                .FirstOrDefaultAsync();
        }
    }
}