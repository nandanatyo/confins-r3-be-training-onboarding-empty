using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.Common;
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
        private readonly ILoanTrObService iLoanTrObService;

        public BookTrService(TemplateContext context, Func<BaseDbContext, IRepository>
            repository, IBookTrObService iBookTrObService, ILoanTrObService iLoanTrObService,
            IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
            this.iLoanTrObService = iLoanTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBook> AddBook(ReqAddBook req)
        {
            if (req.StockAvailable <= 0)
                throw new Exception(ExceptionConstant.STOCK_INVALID);

            if (req.PublishDate > DateTime.Now)
                throw new Exception(ExceptionConstant.INVALID_PUBLISH_DATE);

            bool isExist = await iBookTrObService.IsBookExist(req.BookTitle, req.BookAuthorName);

            if (isExist)
                throw new Exception(ExceptionConstant.BOOK_ALREADY_EXISTS);

            Book book = new Book
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate,
            };

            try
            {
                await repository.AddAsync(book);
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
            Book book = await iBookTrObService.GetBookById(new ReqByIdObj { id = request.id });

            if (book == null)
                throw new Exception(ExceptionConstant.BOOK_NOT_FOUND);

            var loanDetails = await iLoanTrObService.GetLoanDetailsByBookId(request);

            if (loanDetails != null && loanDetails.Any())
                throw new Exception(ExceptionConstant.BOOK_IN_USE);

            repository.Remove(book);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBook> EditBook(ReqEditBook request)
        {
            Book book = await iBookTrObService.GetBookById(new ReqByIdObj { id = request.BookId });

            if (book == null)
                throw new Exception(ExceptionConstant.BOOK_NOT_FOUND);

            if (request.StockAvailable <= 0)
                throw new Exception(ExceptionConstant.STOCK_INVALID);

            if (request.PublishDate > DateTime.Now)
                throw new Exception(ExceptionConstant.INVALID_PUBLISH_DATE);

            bool isExist = await iBookTrObService.IsBookDuplicate(request.BookId, request.BookTitle, request.BookAuthorName);

            if (isExist &&
                (book.BookTitle != request.BookTitle ||
                 book.BookAuthorName != request.BookAuthorName))
            {
                throw new Exception(ExceptionConstant.BOOK_ALREADY_EXISTS);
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

        public async Task<ResListBook> GetAllBooks()
        {
            var books = await iBookTrObService.GetAllBooks();

            if (books == null || !books.Any())
            {
                throw new Exception(ExceptionConstant.BOOKS_NOT_FOUND);
            }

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

        public async Task<ResBook> GetBookByBookId(ReqByIdObj req)
        {
            Book book = await iBookTrObService.GetBookById(req);

            if (book == null)
            {
                throw new Exception(ExceptionConstant.BOOK_NOT_FOUND);
            }

            return new ResBook
            {
                BookId = req.id,
                BookAuthorName = book.BookAuthorName,
                BookTitle = book.BookTitle,
                BookCategory = book.BookCategory,
                BookPublisher = book.BookPublisher,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate,
            };
        }
    }
}
