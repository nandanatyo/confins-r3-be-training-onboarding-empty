using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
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

        public BookTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository)
            : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Book> AddBook(ReqAddBookObj req)
        {
            // VALIDASI
            if (req.StockAvailable == 0)
                throw new AdInsCustomException(ExceptionConstant.BOOK_STOCK_EMPTY);

            if (req.PublishDate > DateTime.Now)
                throw new AdInsCustomException(ExceptionConstant.INVALID_PUBLISH_DATE);

            bool isDuplicate = await context.Book
                .AnyAsync(x => x.BookTitle == req.BookTitle && x.BookAuthorName == req.BookAuthorName);

            if (isDuplicate)
                throw new AdInsCustomException(ExceptionConstant.DUPL_BOOK);

            Book newBook = new Book
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate
            };

            await repository.AddAsync(newBook);
            await repository.SaveChangesAsync();

            return newBook;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Book> EditBook(ReqBookObj req)
        {
            Book book = await context.Book
                .FirstOrDefaultAsync(x => x.BookId == req.BookId);

            if (book == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] {$"BookId: {req.BookId}"});

            if (req.StockAvailable == 0)
                throw new AdInsCustomException(ExceptionConstant.BOOK_STOCK_EMPTY);

            if (req.PublishDate > DateTime.Now)
                throw new AdInsCustomException(ExceptionConstant.INVALID_PUBLISH_DATE);

            bool isDuplicate = await context.Book
                .AnyAsync(x => x.BookTitle == req.BookTitle
                            && x.BookAuthorName == req.BookAuthorName
                            && x.BookId != req.BookId);

            if (isDuplicate)
                throw new AdInsCustomException(ExceptionConstant.DUPL_BOOK);

            book.BookTitle = req.BookTitle;
            book.BookAuthorName = req.BookAuthorName;
            book.BookPublisher = req.BookPublisher;
            book.BookCategory = req.BookCategory;
            book.StockAvailable = req.StockAvailable;
            book.PublishDate = req.PublishDate;

            await repository.SaveChangesAsync();

            return book;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<bool> DeleteBook(ReqByIdObj req)
        {
            Book book = await context.Book
                .FirstOrDefaultAsync(x => x.BookId == req.Id);

            if (book == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"BookId: {req.Id}" });

            bool isUsed = await context.LoanDetail
                .AnyAsync(x => x.BookId == req.Id);

            if (isUsed)
                throw new AdInsCustomException(ExceptionConstant.BOOK_STILL_USED);

            context.Book.Remove(book);
            await repository.SaveChangesAsync();

            return true;
        }
    }
}
