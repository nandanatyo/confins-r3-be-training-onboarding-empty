using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities.AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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

        public async Task<Book> GetBookById(ReqByIdObj req)
        {
            Book book = await context.Book
                .Where(x => x.BookId == req.Id)
                .FirstOrDefaultAsync();

            if (book == null)
                throw new AdInsCustomException(
                    ExceptionConstant.DATA_NOT_FOUND,
                    new[] { $"BookId: {req.Id}" }
                );

            return book;
        }

        public async Task<ResListBookObj> GetAllBook()
        {
            ResListBookObj res = new ResListBookObj();

            res.ListBook = await (from b in context.Book
                                  select new ResBookObj
                                  {
                                      BookId = b.BookId,
                                      BookTitle = b.BookTitle,
                                      BookAuthorName = b.BookAuthorName,
                                      BookPublisher = b.BookPublisher,
                                      BookCategory = b.BookCategory,
                                      StockAvailable = b.StockAvailable,
                                      PublishDate = b.PublishDate
                                  }).ToListAsync();

            return res;
        }
    }
}
