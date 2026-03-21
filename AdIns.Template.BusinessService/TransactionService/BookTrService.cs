using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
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
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly IBookTrObService iBookTrObService;

        public BookTrService(
            TemplateContext context,
            Func<BaseDbContext, IRepository> repository,
            IHttpContextAccessor accessor,
            IBookTrObService iBookTrObService
        ) : base(accessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task<ResBookObj> AddEditBook(ReqAddEditBookObj req)
        {
            if (req.stock_available <= 0)
                throw new Exception("Stock tidak boleh 0");

            if (req.publish_date > DateTime.Now)
                throw new Exception("Publish date tidak valid");

            bool isDuplicate = await iBookTrObService
                .IsDuplicate(req.book_title, req.book_author_name, req.book_id);

            if (isDuplicate)
                throw new Exception("Buku sudah ada");

            Book Book;

            if (req.book_id == null)
            {
                Book = new Book();
                await repository.AddAsync(Book);
            }
            else
            {
                ReqByIdObj id = new ReqByIdObj { id = req.book_id.Value};
                Book = await iBookTrObService.GetById(id);
                if (Book == null)
                    throw new Exception("Book tidak ditemukan");
            }


            Book.BookTitle = req.book_title;
            Book.BookAuthorName = req.book_author_name;
            Book.BookPublisher = req.book_publisher;
            Book.BookCategory = req.book_category;
            Book.StockAvailable = req.stock_available;
            Book.PublishDate = req.publish_date;

            await repository.SaveChangesAsync();

            return new ResBookObj
            {
                book_id = Book.BookId,
                book_title = Book.BookTitle,
                book_author_name = Book.BookAuthorName,
                book_publisher = Book.BookPublisher,
                book_category = Book.BookCategory,
                stock_available = Book.StockAvailable,
                publish_date = Book.PublishDate
            };
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj req)
        {
            Book book = await iBookTrObService.GetById(req);

            if (book == null)
                throw new Exception("Book tidak ditemukan");

            context.BOOK.Remove(book);
            await repository.SaveChangesAsync();
        }
    }
}
