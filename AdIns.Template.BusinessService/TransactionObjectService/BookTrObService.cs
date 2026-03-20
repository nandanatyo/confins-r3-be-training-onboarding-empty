using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class BookTrObService : BaseService, IBookTrObService
    {
        private readonly TemplateContext context;

        public BookTrObService(
            TemplateContext context,
            IHttpContextAccessor accessor
        ) : base(accessor)
        {
            this.context = context;
        }


        public async Task<ResBookObj> GetBookByBookId(long bookId)
        {
            return await context.Book
                .Where(b => b.BookId == bookId)
                .Select(b => new ResBookObj
                {
                    BookId = b.BookId,
                    BookTitle = b.BookTitle,
                    BookAuthorName = b.BookAuthorName,
                    BookPublisher = b.BookPublisher,
                    BookCategory = b.BookCategory,
                    StockAvailable = b.StockAvailable,
                    PublishDate = b.PublishDate
                })
                .FirstOrDefaultAsync();
        }



        public async Task<ResListBookObj> GetAllBooks()
        {
            ResListBookObj res = new ResListBookObj();

            res.ListBookObj = await context.Book
                .Select(b => new ResBookObj
                {
                    BookId = b.BookId,
                    BookTitle = b.BookTitle,
                    BookAuthorName = b.BookAuthorName,
                    BookPublisher = b.BookPublisher,
                    BookCategory = b.BookCategory,
                    StockAvailable = b.StockAvailable,
                    PublishDate = b.PublishDate
                })
                .ToListAsync();

            return res;
        }


    }
}
