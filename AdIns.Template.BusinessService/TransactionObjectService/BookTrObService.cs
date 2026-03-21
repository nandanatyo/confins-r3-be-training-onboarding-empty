using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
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
        private IRepository repository;

        public BookTrObService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);

        }

        public async Task<Book> GetBookByTitleAndAuthor(ReqByTitleAndAuthorObj req)
        {
            return await context.Book.Where(x => x.BookAuthorName == req.BookAuthorName && x.BookTitle == req.BookTitle).FirstOrDefaultAsync();
        }

        public async Task<Book> GetBookById(ReqByIdObj req)
        {
            Book book = context.Book.Where(x => x.BookId == req.Id).FirstOrDefaultAsync().Result;
            return book;
        }
    }
}