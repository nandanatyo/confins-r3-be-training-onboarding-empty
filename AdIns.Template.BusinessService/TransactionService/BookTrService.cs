using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.book;
using AdIns.Template.DTO.Request.general;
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

        public BookTrService (TemplateContext context, IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IBookTrObService iBookTrObService) : base (iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }
        // Add
        [Decorate(typeof(TransactionHandler))]
        public async Task AddBook (ReqAddBookObj req)
        {
            // Validate Stock
            if (req.StockAvailable <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }
            // Validate Publishing
            if (req.PublishDate > DateTime.Today)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }

            // Validate duplicate author and title
            Book existBook = await context.Book.Where
                (x => x.BookTitle == req.BookTitle 
                && x.BookAuthorName == req.BookAuthorName)
                .FirstOrDefaultAsync();
            if (existBook != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
            }

            Book addBook = new Book()
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookCategory = req.BookCategory,
                BookPublisher = req.BookPublisher,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate
            };
            await repository.AddAsync(addBook);
            await repository.SaveChangesAsync();
        }

        public async Task EditBook(ReqEditBookObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.BookId
            };
            Book currentBook = await iBookTrObService.GetBookByBookId(reqByIdObj);

            if(currentBook == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            // Validate Stock
            if (req.StockAvailable <= 0)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }
            // Validate Publishing
            if (req.PublishDate > DateTime.Today)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
            }

            // Validate duplicate author and title
            Book existBook = await context.Book.Where
                (x => x.BookTitle == req.BookTitle
                && x.BookAuthorName == req.BookAuthorName 
                && x.BookId != currentBook.BookId)
                .FirstOrDefaultAsync();
            if (existBook != null)
            {
                throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
            }

            currentBook.BookTitle = req.BookTitle;
            currentBook.BookAuthorName = req.BookAuthorName;
            currentBook.BookCategory = req.BookCategory;
            currentBook.BookPublisher = req.BookPublisher;
            currentBook.StockAvailable = req.StockAvailable;
            currentBook.PublishDate = req.PublishDate;

            await repository.SaveChangesAsync();
        }

        public async Task DeleteBook(ReqDeleteBookObj req)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = req.BookId
            };
            Book currentBook = await iBookTrObService.GetBookByBookId(reqByIdObj);

            if (currentBook == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);

            repository.Remove(currentBook);
            await repository.SaveChangesAsync();
        }
    }
}
