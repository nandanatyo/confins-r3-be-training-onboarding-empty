using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Book;
using AdIns.Template.DTO.Res.Book;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService, IBookTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IBookTrObService iBookTrObService;

        public BookTrService(TemplateContext context, Func<BaseDbContext, IRepository>
            repository, IBookTrObService iBookTrObService,
            IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBook> AddBook(ReqAddBook req)
        {
            if (req.StockAvailable <= 0)
                throw new Exception("Stock must be greater than 0");

            if (req.PublishDate > DateTime.Now)
                throw new Exception("Publish date cannot be greater than today");

            bool isExist = await iBookTrObService.IsBookExist(req.BookTitle, req.BookAuthorName);

            if (isExist)
                throw new Exception("Book with the same title and author already exists");

            Book book = new Book
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate,

            };

            await repository.AddAsync(book);

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }

            return new ResBook
            {
                BookId = book.BookId,
                BookTitle = book.BookTitle,
                BookAuthorName = book.BookAuthorName,
                BookPublisher = book.BookPublisher,
                BookCategory = book.BookCategory,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj request)
        {
            var book = await iBookTrObService.GetBookById(new ReqByIdObj { id = request.id });

            if (book == null)
                throw new Exception("Book not found");

            repository.Remove(book);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBook> EditBook(ReqEditBook request)
        {
            var book = await iBookTrObService.GetBookById(new ReqByIdObj { id = request.BookId });

            if (book == null)
                throw new Exception("Book not found");

            if (request.StockAvailable <= 0)
                throw new Exception("Stock must be greater than 0");

            if (request.PublishDate > DateTime.Now)
                throw new Exception("Publish date cannot be greater than today");

            bool isExist = await iBookTrObService.IsBookExistForUpdate(request.BookId, request.BookTitle, request.BookAuthorName);

            if (isExist &&
                (book.BookTitle != request.BookTitle ||
                 book.BookAuthorName != request.BookAuthorName))
            {
                throw new Exception("Book with the same title and author already exists");
            }

            book.BookTitle = request.BookTitle;
            book.BookAuthorName = request.BookAuthorName;
            book.BookPublisher = request.BookPublisher;
            book.BookCategory = request.BookCategory;
            book.StockAvailable = request.StockAvailable;
            book.PublishDate = request.PublishDate;

            await repository.SaveChangesAsync();

            return new ResBook
            {
                BookId = book.BookId,
                BookTitle = book.BookTitle,
                BookAuthorName = book.BookAuthorName,
                BookPublisher = book.BookPublisher,
                BookCategory = book.BookCategory,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate
            };
        }

    }
}
