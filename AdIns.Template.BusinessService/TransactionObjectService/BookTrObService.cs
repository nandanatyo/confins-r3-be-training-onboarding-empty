using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Res.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class BookTrObService : BaseService, IBookTrObService
    {
        private readonly TemplateContext context;

        public BookTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<List<Book>> GetAllBooks()
        {
            return await context.Book.ToListAsync();
        }

        public async Task<Book> GetBookById(ReqByIdObj Req)
        {
            Book book = await context.Book
                .FirstOrDefaultAsync(x => x.BookId == Req.id);

            return book;
        }

        public async Task<bool> IsBookExist(string title, string author)
        {
            return await context.Book
                .AnyAsync(x => x.BookTitle == title &&
                               x.BookAuthorName == author);
        }

        public async Task<bool> IsBookDuplicate(long bookId, string title, string author)
        {
            return await context.Book
                .AnyAsync(x => x.BookId != bookId &&
                               x.BookTitle == title &&
                               x.BookAuthorName == author);
        }

        public async Task<List<Book>> GetBooksByIds(List<long> bookIds)
        {
            return await context.Book
                .Where(x => bookIds.Contains(x.BookId))
                .ToListAsync();
        }
    }
}