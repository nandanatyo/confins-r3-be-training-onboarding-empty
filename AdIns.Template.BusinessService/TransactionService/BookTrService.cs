using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService, IBookTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IBookTrObService iBookTrObService;

        public BookTrService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor, Func<BaseDbContext, IRepository> repository, IBookTrObService iBookTrObService) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Book> AddBook(ReqAddBookObj req)
        {
            Book existingBook = iBookTrObService.GetBookByTitleAndAuthor(new ReqByTitleAndAuthorObj { BookTitle = req.BookTitle, BookAuthorName = req.BookAuthorName }).Result;
            if (existingBook != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_TITLE_AUTHOR);
            }

            if (req.StockAvailable < 1)
            {
                throw new AdInsCustomException(ExceptionConstant.STOCK_BOOK);
            }
            if (req.PublishDate.Date > DateTime.Now.Date)
            {
                throw new AdInsCustomException(ExceptionConstant.PUBLISH_DATE_LTEN);
            }

            Book newBook = new Book()
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate
            };

            try
            {
                await repository.AddAsync(newBook);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return newBook;
        }

        public async Task<Book> UpdBook(ReqUpdBookObj req)
        {
            Book existingBook = iBookTrObService.GetBookById(new ReqByIdObj { Id = req.BookId }).Result;
            if (existingBook == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            var duplicateBook = await context.Book.Where(x => x.BookTitle == req.BookTitle && x.BookAuthorName == req.BookAuthorName && x.BookId != req.BookId).FirstOrDefaultAsync();
            if (duplicateBook != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_TITLE_AUTHOR);
            }

            if (req.StockAvailable < 1)
            {
                throw new AdInsCustomException(ExceptionConstant.STOCK_BOOK);
            }
            if (req.PublishDate.Date > DateTime.Now.Date)
            {
                throw new AdInsCustomException(ExceptionConstant.PUBLISH_DATE_LTEN);
            }

            existingBook.BookTitle = req.BookTitle;
            existingBook.BookAuthorName = req.BookAuthorName;
            existingBook.BookPublisher = req.BookPublisher;
            existingBook.BookCategory = req.BookCategory;
            existingBook.StockAvailable = req.StockAvailable;
            existingBook.PublishDate = req.PublishDate;

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return existingBook;
        }

        public async Task<Book> DelBook(ReqByTitleAndAuthorObj req)
        {
            Book book = iBookTrObService.GetBookByTitleAndAuthor(new ReqByTitleAndAuthorObj { BookTitle = req.BookTitle, BookAuthorName = req.BookAuthorName }).Result;
            if (book == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }

            try
            {
                repository.Remove(book);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }

            return book;
        }
    }
}
