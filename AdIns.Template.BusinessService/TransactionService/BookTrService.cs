using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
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

        public BookTrService(TemplateContext context, Func<BaseDbContext, IRepository> repository,
            IBookTrObService iBookTrObService, IHttpContextAccessor ContextAncessor) : base(ContextAncessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<Book> AddEditBook(ReqAddEditBookObj req)
        {
            Book book = new Book();
            if(req.StockAvailable <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Stock must be more than 0" });
            }
            if(req.PublishDate.Date > DateTime.Today)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Book's publish date can not be in the future" });
            }
            ResBookObj resTitleAuthor = await iBookTrObService.GetBookByBookTitleAndAuthor(req.BookTitle, req.BookAuthor);
            if(resTitleAuthor != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPLICATE, new[] { "Same author & title already exists" });
            }
            if (req.BookId != null)
            {
                book = await iBookTrObService.GetBookEntById(new ReqByIdObj { Id = (long) req.BookId });
                if (book == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Book with id {req.BookId} not found" });
                }
                book.BookTitle = req.BookTitle;
                book.BookAuthorName = req.BookAuthor;
                book.BookCategory = req.BookCategory;
                book.BookPublisher = req.BookPublisher;
                book.PublishDate = req.PublishDate;
                book.StockAvailable = req.StockAvailable;
            }
            else
            {
                book = new()
                {
                    BookTitle = req.BookTitle,
                    BookAuthorName = req.BookAuthor,
                    BookCategory = req.BookCategory,
                    BookPublisher = req.BookPublisher,
                    PublishDate = req.PublishDate,
                    StockAvailable = req.StockAvailable,
                };
                await repository.AddAsync(book);
            }
            try
            {
                await repository.SaveChangesAsync();
                return book;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj req)
        {
            Book book = await iBookTrObService.GetBookEntById(new ReqByIdObj { Id = req.Id });
            if (book == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"Book with id {req.Id} not found" });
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
        }
    }
}
