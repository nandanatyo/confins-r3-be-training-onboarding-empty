using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Generic;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IBookTrObService iBookTrObService;

        public BookTrService(
            TemplateContext context,
            IHttpContextAccessor accessor,
            Func<BaseDbContext, IRepository> repository,
            IBookTrObService iBookTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        // ADD + EDIT
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> AddEditBook(ReqAddEditBookObj req)
        {
            if (req == null)
                throw new Exception("Request tidak boleh null");

            // VALIDATION 
            if (req.StockAvailable == 0)
                throw new Exception("Stock tidak boleh 0");

            if (req.PublishDate > DateTime.Now)
                throw new Exception("Publish date tidak valid");

            var existing = await iBookTrObService.GetBookByTitleAuthor(
                new ReqByTitleAuthorObj
                {
                    Title = req.BookTitle,
                    Author = req.BookAuthorName
                });

            // ADD
            if (req.BookId == null || req.BookId == 0)
            {
                if (existing != null)
                    throw new Exception("Book sudah ada");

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
            }
            else
            {
                // EDIT
                var book = await context.Book
                    .FirstOrDefaultAsync(x => x.BookId == req.BookId);

                if (book == null)
                    throw new Exception("Book tidak ditemukan");

                // check duplicate (exclude diri sendiri)
                if (existing != null && existing.BookId != req.BookId)
                    throw new Exception("Book sudah ada");

                book.BookTitle = req.BookTitle;
                book.BookAuthorName = req.BookAuthorName;
                book.BookPublisher = req.BookPublisher;
                book.BookCategory = req.BookCategory;
                book.StockAvailable = req.StockAvailable;
                book.PublishDate = req.PublishDate;
            }

            await repository.SaveChangesAsync();

            return new ResponseSuccessObj();
        }

        // DELETE
        [Decorate(typeof(TransactionHandler))]
        public async Task<ResponseSuccessObj> DeleteBook(ReqByIdObj req)
        {
            var book = await iBookTrObService.GetBookById(req);

            if (book == null)
                throw new Exception("Book tidak ditemukan");

            context.Book.Remove(book);
            await repository.SaveChangesAsync();

            return new ResponseSuccessObj();
        }
    }
}
