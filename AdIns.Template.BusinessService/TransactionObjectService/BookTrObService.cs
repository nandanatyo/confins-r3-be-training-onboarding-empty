using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.book;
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
    public class BookTrObService : BaseService , IBookTrObService
    {
        private readonly TemplateContext context;
        public BookTrObService(TemplateContext context, IHttpContextAccessor iHttpContextAccessor)
            : base(iHttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<Book> GetBookByBookTitle (ReqByNameObj req)
        {
            Book book = await context.Book.Where(x => x.BookTitle == req.name).FirstOrDefaultAsync();
            return book;
        }

        public async Task<Book> GetBookByBookId(ReqByIdObj req)
        {
            Book book = await context.Book.Where(x => x.BookId == req.id).FirstOrDefaultAsync();
            return book;
        }

        public async Task<ResListBookObj> GetAllBooks()
        {
            ResListBookObj res = new ResListBookObj();
            
            res.ListBookObj = (from b in context.Book
                               select new ResBookObj
                               {
                                   BookId = b.BookId,
                                   BookTitle = b.BookTitle,
                                   BookAuthorName = b.BookAuthorName,
                                   PublishDate = b.PublishDate,
                                   BookCategory = b.BookCategory,
                                   BookPublisher = b.BookPublisher,
                                   StockAvailable = b.StockAvailable
                               }).ToList();
            return res;
        }
    }
}
