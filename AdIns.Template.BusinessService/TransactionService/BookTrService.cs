using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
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
        TemplateContext context;
        IRepository repository;
        IBookTrObService iBookTrObService;
        public BookTrService(TemplateContext context,
            Func<BaseDbContext, IRepository> repository, 
            IBookTrObService iBookTrObService,
            IHttpContextAccessor iHttpContextAccessor) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBookObj> AddBook(ReqAddBookObj request)
        {
            if(request.StockAvailable <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Stock Available cannot be 0 or less than 0!" });
            }

            ReqByTitleObj reqBookByTitle = new ReqByTitleObj
            {
                Title = request.BookTitle
            };

            ReqCheckBookDuplicateObj reqCheckDuplicate = new ReqCheckBookDuplicateObj
            {
                Title = request.BookTitle,
                BookAuthorName = request.BookAuthorName,
            };

            bool isDuplicate = await iBookTrObService.IsBookDuplicate(reqCheckDuplicate);

            if(isDuplicate)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "This Book Title by this Author already exists!" });
            }

            if(request.PublishDate > DateTime.Now)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Publish Date cannot be later than today!" });
            }

            var newBook = new Book()
            {
                BookTitle = request.BookTitle,
                BookAuthorName = request.BookAuthorName,
                BookPublisher = request.BookPublisher,
                BookCategory = request.BookCategory,
                StockAvailable = request.StockAvailable,
                PublishDate = request.PublishDate,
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
            return new ResBookObj
            {
                BookId = newBook.BookId,
                BookTitle = request.BookTitle,
                BookAuthorName = request.BookAuthorName,
                BookPublisher = request.BookPublisher,
                BookCategory = request.BookCategory,
                StockAvailable = request.StockAvailable,
                PublishDate = request.PublishDate,
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj request)
        {
            Book book = await iBookTrObService.GetBookByBookId(request);

            if (book == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Book" });
            }

            try
            {
                repository.Remove(book);
                await repository.SaveChangesAsync();
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBookObj> EditBook(ReqEditBookObj request)
        {
            if (request.StockAvailable <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Stock Available cannot be 0 or less than 0!!" });
            }

            ReqByIdObj reqBookById = new ReqByIdObj
            {
                Id = request.BookId
            };

            Book existingBook = await iBookTrObService.GetBookByBookId(reqBookById);

            if (existingBook == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { "Book" });
            }

            ReqCheckBookDuplicateObj reqCheckDuplicate = new ReqCheckBookDuplicateObj
            {
                BookId = request.BookId,
                Title = request.BookTitle,
                BookAuthorName = request.BookAuthorName,
            };

            bool isDuplicate = await iBookTrObService.IsBookDuplicate(reqCheckDuplicate);

            if (isDuplicate)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "This Book Title by this Author already exists!" });
            }

            if (request.PublishDate > DateTime.Now)
            {
                throw new AdInsCustomException(ExceptionConstant.BAD_REQUEST, new[] { "Publish Date cannot be later than today!" });
            }

            try
            {
                existingBook.BookTitle = request.BookTitle;
                existingBook.BookAuthorName = request.BookAuthorName;
                existingBook.BookPublisher = request.BookPublisher;
                existingBook.BookCategory = request.BookCategory;
                existingBook.StockAvailable = request.StockAvailable;
                existingBook.PublishDate = request.PublishDate;

                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.Message ?? ex.Message);
            }
            return new ResBookObj
            {
                BookId = existingBook.BookId,
                BookTitle = existingBook.BookTitle,
                BookAuthorName = existingBook.BookAuthorName,
                BookPublisher = existingBook.BookPublisher,
                BookCategory = existingBook.BookCategory,
                StockAvailable = existingBook.StockAvailable,
                PublishDate = existingBook.PublishDate,
            };
        }
    }
}
