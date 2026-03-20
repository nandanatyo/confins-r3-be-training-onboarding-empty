using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using DocumentFormat.OpenXml.ExtendedProperties;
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
            Func<BaseDbContext, IRepository> repository,
            IBookTrObService iBookTrObService
            ): base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditBook(ReqAddEditBookObj request)
        {
            // 1. Validasi STOCK_AVAILABLE tidak boleh 0
            if (request.StockAvailable <= 0)
                throw new Exception("Stock tidak boleh 0");

            // 2. Validasi Publish Date
            if (request.PublishDate > DateTime.Now)
                throw new Exception("Publish date tidak boleh melebihi hari ini");

            Book book;

            // ================= ADD =================
            if (request.BookId == 0)
            {
                // cek duplicate
                var isExist = await context.Books
                    .AnyAsync(x => x.BookTitle == request.BookTitle
                                && x.BookAuthorName == request.BookAuthorName);

                if (isExist)
                    throw new Exception("Buku dengan Title dan Author yang sama sudah ada");

                book = new Book
                {
                    BookTitle = request.BookTitle,
                    BookAuthorName = request.BookAuthorName,
                    BookPublisher = request.BookPublisher,
                    BookCategory = request.BookCategory,
                    StockAvailable = request.StockAvailable,
                    PublishDate = request.PublishDate
                };

                await repository.AddAsync(book);
            }

            // ================= EDIT =================
            else
            {
                book = await context.Books
                    .FirstOrDefaultAsync(x => x.BookId == request.BookId);

                if (book == null)
                    throw new Exception("Book tidak ditemukan");

                // cek duplicate (exclude dirinya sendiri)
                var isExist = await context.Books
                    .AnyAsync(x => x.BookTitle == request.BookTitle
                                && x.BookAuthorName == request.BookAuthorName
                                && x.BookId != request.BookId);

                if (isExist)
                    throw new Exception("Buku dengan Title dan Author yang sama sudah ada");

                // update
                book.BookTitle = request.BookTitle;
                book.BookAuthorName = request.BookAuthorName;
                book.BookPublisher = request.BookPublisher;
                book.BookCategory = request.BookCategory;
                book.StockAvailable = request.StockAvailable;
                book.PublishDate = request.PublishDate;
            }

            try
            {
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqDeleteBookObj request)
        {
            ReqByIdObj reqByIdObj = new ReqByIdObj()
            {
                id = request.Bookid
            };

            Book book = iBookTrObService.GetBookByBookId(reqByIdObj).Result;
            if (book == null)
            {
                throw new Exception("Book tidak ditemukan");
            }
            try
            {
                repository.Remove(book);
                await repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
