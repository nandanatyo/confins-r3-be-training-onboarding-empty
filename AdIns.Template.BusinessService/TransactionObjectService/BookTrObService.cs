using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Service;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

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

    public async Task<ResGetAllBooksObj> GetAllBooks()
    {
        var books = await context.Books
            .AsNoTracking()
            .Select(x => new ResBookObj
            {
                BookId = x.BookId,
                BookTitle = x.BookTitle,
                BookAuthor = x.BookAuthor,
                BookPublisher = x.BookPublisher,
                BookCategory = x.BookCategory,
                StockAvailable = x.StockAvailable,
                PublishDate = x.PublishDate
            })
            .ToListAsync();

        return new ResGetAllBooksObj
        {
            Books = books
        };
    }

    public async Task<ResBookObj> GetBookById(ReqByIdObj req)
    {

        var book = await context.Books
            .Where(x => x.BookId == req.Id)
            .Select(x => new ResBookObj
            {
                BookId = x.BookId,
                BookTitle = x.BookTitle,
                BookAuthor = x.BookAuthor,
                BookPublisher = x.BookPublisher,
                BookCategory = x.BookCategory,
                StockAvailable = x.StockAvailable,
                PublishDate = x.PublishDate
            })
            .FirstOrDefaultAsync();

        if (book == null)
            throw new AdInsCustomException("BOOK_NOT_FOUND");

        return book;
    }
}