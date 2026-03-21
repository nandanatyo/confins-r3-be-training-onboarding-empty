using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AdIns.Template.DTO.Request.General;
using AdIns.DataAccess;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class BookTrObService : BaseService, IBookTrObService
    {
        private readonly TemplateContext context;

        public BookTrObService(TemplateContext context, IHttpContextAccessor ihttpContextAccessor) : base(ihttpContextAccessor)
        {
            this.context = context;
        }

        public async Task<ResBookListObj> GetAllBook()
        {
 
            List<ResBookObj> bookData = await context.BOOK
                .AsNoTracking() 
                .Select(x => new ResBookObj
                {
                    book_id = x.BookId,
                    book_title = x.BookTitle,
                    book_author_name = x.BookAuthorName,
                    book_publisher = x.BookPublisher,
                    book_category = x.BookCategory,
                    stock_available = x.StockAvailable,
                    publish_date = x.PublishDate
                })
                .ToListAsync();

     
            return new ResBookListObj
            {
                ResBookList = bookData
            };
        }

        public async Task<ResDdlBookListObj> GetDdlBook()
        {

            List<ResDdlBookObj> bookData = await context.BOOK
                .AsNoTracking()
                .Where(x => x.StockAvailable > 0)
                .Select(x => new ResDdlBookObj
                {
                    Key = x.BookId.ToString(),
                    Value = x.BookTitle,
                    BookAuthor = x.BookAuthorName
                })
                .ToListAsync();


            return new ResDdlBookListObj
            {
                ReturnObject = bookData
            };
        }

        public async Task<ResBookObj> GetBookById(ReqByIdObj req)
        {
            return await context.BOOK
                .Where(x => x.BookId == req.id)
                .Select(x => new ResBookObj
                {
                    book_id = x.BookId,
                    book_title = x.BookTitle,
                    book_author_name = x.BookAuthorName,
                    book_publisher = x.BookPublisher,
                    book_category = x.BookCategory,
                    stock_available = x.StockAvailable,
                    publish_date = x.PublishDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Book> GetById(ReqByIdObj req)
        {
            return await context.BOOK.FirstOrDefaultAsync(x => x.BookId == req.id);
        }

        public async Task<ResBookCategoryListObj> GetAllBookCategory()
        {
            var categories = await context.BOOK
                .AsNoTracking()
                .Select(x => x.BookCategory)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync();

            return new ResBookCategoryListObj
            {
                ResBookCategoryList = categories
                    .Select(x => new ResBookCategoryObj
                    {
                        book_category = x
                    })
                    .ToList()
            };
        }

        public async Task<ResBookListObj> GetBookByLoanNo(ReqByNoObj req)
        {
            var bookList = await (
                from lh in context.LOAN_HEADER
                join ld in context.LOAN_DETAIL
                    on lh.LoanHeaderId equals ld.LoanHeaderId
                join b in context.BOOK
                    on ld.BookId equals b.BookId
                where lh.LoanNo == req.no
                select new ResBookObj
                {
                    book_id = b.BookId,
                    book_title = b.BookTitle,
                    book_author_name = b.BookAuthorName,
                    book_publisher = b.BookPublisher,
                    book_category = b.BookCategory
                }
            ).ToListAsync();

            return new ResBookListObj
            {
                ResBookList = bookList
            };
        }

        public async Task<bool> IsDuplicate(string title, string author, long? excludeId)
        {
            return await context.BOOK.AnyAsync(x =>
                x.BookTitle == title &&
                x.BookAuthorName == author &&
                (excludeId == null || x.BookId != excludeId)
            );
        }
    }
}
