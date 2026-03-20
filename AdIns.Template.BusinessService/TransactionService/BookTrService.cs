using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService , IBookTrService
    {
        private readonly IBookTrObService iBookTrObService;
        private readonly TemplateContext context;
        private IRepository repository;
        public BookTrService(IBookTrObService iBookTrObService,
             IHttpContextAccessor iHttpContextAssesor, TemplateContext context,
            Func<BaseDbContext, IRepository> repository) : base(iHttpContextAssesor)
        {
            this.iBookTrObService = iBookTrObService;
            this.context = context;
            this.repository = repository(context);
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddEditBook(ReqAddEditBookObj request)
        {
            Book book;
            if (request.BookId == 0)
            {
                //============ADD===============

                //validasi book title dan book author name ada atau tidak (kombinasi)
                book = await context.Books.Where(x => 
                x.BookTitle == request.BookTitle && 
                x.BookAuthorName == request.BookAuthorName).FirstOrDefaultAsync();
                if(book != null)
                {
                    throw new Exception("Book Title with the same Book Author already exist");
                }

                //validasi publish date tidak boleh lebih dari sekarang
                if (request.PublishDate.Date > DateTime.Today) {
                    throw new Exception("Publish Date cannot be more than today's date");
                }

                //validasi stock != 0
                if(request.StockAvailable == 0)
                {
                    throw new Exception("Stock Available cannot be 0");
                }

                Book newBook = new Book()
                {
                    BookTitle = request.BookTitle,
                    BookAuthorName = request.BookAuthorName,
                    BookCategory = request.BookCategory,
                    BookPublisher = request.BookPublisher,
                    StockAvailable = request.StockAvailable,
                    PublishDate = request.PublishDate
                };

                await repository.AddAsync(newBook);
            }
            else
            {
                book = await context.Books.Where(x=>x.BookId == request.BookId).FirstOrDefaultAsync();

                if (book == null)
                {
                    throw new Exception("Book ID is not found");
                }
                else
                {
                    Book validateBook = await context.Books.Where(x =>
                    x.BookTitle == request.BookTitle &&
                    x.BookAuthorName == request.BookAuthorName && x.BookId != request.BookId).FirstOrDefaultAsync();
                    if (validateBook != null)
                    {
                        throw new Exception("Book Title with the same Book Author already exist");
                    }

                    //validasi publish date tidak boleh lebih dari sekarang
                    if (request.PublishDate.Date > DateTime.Today)
                    {
                        throw new Exception("Publish Date cannot be more than today's date");
                    }

                    //validasi stock != 0
                    if (request.StockAvailable == 0)
                    {
                        throw new Exception("Stock Available cannot be 0");
                    }

                    book.BookId = book.BookId;
                    book.BookTitle = request.BookTitle;
                    book.BookAuthorName = request.BookAuthorName;
                    book.BookPublisher  = request.BookPublisher;
                    book.BookCategory = request.BookCategory;
                    book.StockAvailable = request.StockAvailable;
                    book.PublishDate = request.PublishDate;
                }

            }
                try
                {
                    await repository.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.InnerException.ToString());
                }
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DelBook(ReqByIdObj req)
        {
            try
            {
                Book book = await context.Books.Where(x => x.BookId == req.Id).FirstOrDefaultAsync();
                if(book == null)
                {
                    throw new Exception("Book ID Not found");
                }
                else
                {
                    repository.Remove(book);
                    await repository.SaveChangesAsync();
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.ToString());
            }
        }
    }
}
