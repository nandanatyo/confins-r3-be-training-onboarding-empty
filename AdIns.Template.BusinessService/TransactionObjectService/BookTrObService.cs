using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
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

        public BookTrObService(TemplateContext context,
            IHttpContextAccessor accessor) : base(accessor)
        {
            this.context = context;
        }

        public async Task<Book> GetBookById(ReqByIdObj req)
        {
            return await context.Book
                .FirstOrDefaultAsync(x => x.BookId == req.id);
        }

        public async Task<Book> GetBookByTitleAuthor(ReqByTitleAuthorObj req)
        {
            return await context.Book
    .FirstOrDefaultAsync(x =>
        x.BookTitle.ToLower() == (req.Title ?? "").ToLower() &&
        x.BookAuthorName.ToLower() == (req.Author ?? "").ToLower()
    );
        }

        public async Task<ResListBookObj> GetAllBook()
        {
            ResListBookObj res = new ResListBookObj();

            res.ListBook = await context.Book
                .Select(x => new ResBookObj
                {
                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    BookAuthorName = x.BookAuthorName,
                    BookPublisher = x.BookPublisher,
                    BookCategory = x.BookCategory,
                    StockAvailable = x.StockAvailable,
                    PublishDate = x.PublishDate
                }).ToListAsync();

            return res;
        }
        public async Task<ResListBookObj> SearchBook(ReqSearchBookObj req)
        {
            var query = context.Book.AsQueryable();

            if (!string.IsNullOrEmpty(req.Title))
            {
                query = query.Where(x => x.BookTitle.ToLower().Contains(req.Title.ToLower()));
            }

            if (!string.IsNullOrEmpty(req.Author))
            {
                query = query.Where(x => x.BookAuthorName.ToLower().Contains(req.Author.ToLower()));
            }

            ResListBookObj res = new ResListBookObj();

            res.ListBook = await query
                .Select(x => new ResBookObj
                {
                    BookId = x.BookId,
                    BookTitle = x.BookTitle,
                    BookAuthorName = x.BookAuthorName,
                    BookPublisher = x.BookPublisher,
                    BookCategory = x.BookCategory,
                    StockAvailable = x.StockAvailable,
                    PublishDate = x.PublishDate
                }).ToListAsync();

            return res;
        }
    }
}
