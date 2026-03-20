using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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

        public BookTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAssesor) : base(iHttpContextAssesor)
        {
            this.context = context;
        }

        public async Task<ResBookObj> GetBookByBookId(ReqByIdObj request)
        {
            ResBookObj book = (
                from b in context.Books
                where b.BookId == request.Id
                select new ResBookObj
                {
                    BookId = b.BookId,
                    BookAuthorName = b.BookAuthorName,
                    BookTitle = b.BookTitle,
                    BookCategory = b.BookCategory,
                    BookPublisher = b.BookPublisher,
                    StockAvailable = b.StockAvailable,
                    PublishDate = b.PublishDate
                }
            ).AsNoTracking().FirstOrDefaultAsync().Result;

            return book;
        }

        public async Task<ResListAllBook> GetListAllBook()
        {
            ResListAllBook res = new ResListAllBook();
            res.ListBook = (
                from b in context.Books
                select new ResBookObj
                {
                    BookId = b.BookId,
                    BookAuthorName = b.BookAuthorName,
                    BookTitle = b.BookTitle,
                    BookPublisher = b.BookPublisher,
                    BookCategory = b.BookCategory,
                    StockAvailable = b.StockAvailable,
                    PublishDate = b.PublishDate
                }).ToList();

            return res;
        }
    }
}
