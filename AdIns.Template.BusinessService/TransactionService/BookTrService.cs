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

        public BookTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository, IBookTrObService iBookTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task <Book> AddEditBook(ReqAddEditBookObj req)
        {
            if (req.StockAvailable <= 0)
            {
                throw new Exception("Stock available cannot be 0!");
            }


            if (req.PublishDate > DateTime.Now)
            {
                throw new Exception("Publish date cannot exceed this date!");
            }


            var duplicateBook = await context.Set<Book>()
                .FirstOrDefaultAsync(x =>
                    x.BookTitle == req.BookTitle &&
                    x.BookAuthorName == req.BookAuthorName 
                );

            if (duplicateBook != null)
            {
                throw new Exception("Book title and Author name combination already exists!");
            }



            var currentBook = await context.Set<Book>()
                .FirstOrDefaultAsync(x => x.BookId == req.BookId);
            Book newBook = new Book();
            if (currentBook != null)
            {
                currentBook.BookTitle = req.BookTitle;
                currentBook.BookAuthorName = req.BookAuthorName;
                currentBook.BookPublisher = req.BookPublisher;
                currentBook.BookCategory = req.BookCategory;
                currentBook.StockAvailable = req.StockAvailable;
                currentBook.PublishDate = req.PublishDate;
            }
            else
            {
                newBook = new Book()
                {
                    BookTitle = req.BookTitle,
                    BookAuthorName = req.BookAuthorName,
                    BookPublisher = req.BookPublisher,
                    BookCategory = req.BookCategory,
                    StockAvailable = req.StockAvailable,
                    PublishDate = req.PublishDate,
                };

                await repository.AddAsync(newBook);
            }

            await repository.SaveChangesAsync();
            
            if(currentBook != null)
            {
                return currentBook;
            }
            else
            {
                return newBook;
            }
        }



        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBookById(ReqDeleteBookObj req)
        {
            var currentBook = await context.Set<Book>()
                .FirstOrDefaultAsync(x => x.BookId == req.BookId);

            if (currentBook == null)
            {
                throw new Exception("BookId not found!");
            }


            bool isUsed = await context.LoanDetail
                .AnyAsync(x => x.BookId == req.BookId);

            if (isUsed)
            {
                throw new AdInsCustomException(ExceptionConstant.BOOK_STILL_USED);
            }

            repository.Remove(currentBook);
            await repository.SaveChangesAsync();
        }

    }
}