using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.book;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response;
using System.Collections.Generic;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService, IBookTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public BookTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository)
            : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddBook(ReqAddBookObj req)
        {
            if (req.StockAvailable <= 0)
                throw new Exception("STOCK_AVAILABLE tidak boleh 0 atau kurang");

            if (req.PublishDate.Date > DateTime.Now.Date)
                throw new Exception("PUBLISH_DATE tidak boleh melebihi hari ini");

            var isDuplicate = await context.Set<Book>().AnyAsync(x =>
                x.BookTitle == req.BookTitle && x.BookAuthorName == req.BookAuthorName);

            if (isDuplicate)
                throw new Exception("Kombinasi Judul Buku dan Penulis sudah terdaftar");

            Book newBook = new Book()
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName,
                BookPublisher = req.BookPublisher,
                BookCategory = req.BookCategory,
                StockAvailable = req.StockAvailable,
                PublishDate = req.PublishDate
            };

            await repository.AddAsync(newBook);
            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditBook(ReqEditBookObj req)
        {
            var book = await context.Set<Book>().FirstOrDefaultAsync(x => x.BookId == req.BookId);
            if (book == null) throw new Exception("Buku tidak ditemukan");

            if (req.StockAvailable <= 0) throw new Exception("STOCK_AVAILABLE tidak boleh 0");
            if (req.PublishDate.Date > DateTime.Now.Date) throw new Exception("PUBLISH_DATE tidak boleh melebihi hari ini");

            var isDuplicate = await context.Set<Book>().AnyAsync(x =>
                x.BookTitle == req.BookTitle &&
                x.BookAuthorName == req.BookAuthorName &&
                x.BookId != req.BookId);

            if (isDuplicate) throw new Exception("Kombinasi Judul Buku dan Penulis sudah terdaftar");

            book.BookTitle = req.BookTitle;
            book.BookAuthorName = req.BookAuthorName;
            book.BookPublisher = req.BookPublisher;
            book.BookCategory = req.BookCategory;
            book.StockAvailable = req.StockAvailable;
            book.PublishDate = req.PublishDate;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj req)
        {
            var book = await context.Set<Book>().FirstOrDefaultAsync(x => x.BookId == req.Id);
            if (book == null) throw new Exception("Buku tidak ditemukan");

            repository.Remove(book);
            await repository.SaveChangesAsync();
        }

        public async Task<Book> GetBookByBookId(ReqByIdObj req)
        {
            return await context.Set<Book>()
                .Where(x => x.BookId == req.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<List<ResBookTitleObj>> GetAllBookTitle()
        {
            return await context.Book
                .Select(b => new ResBookTitleObj
                {
                    BookTitle = b.BookTitle,
                    BookAuthor = b.BookAuthorName
                })
                .AsNoTracking()
                .ToListAsync();
        }
    }
}