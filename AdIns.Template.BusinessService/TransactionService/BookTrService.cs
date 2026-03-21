using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Book;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class BookTrService : BaseService, IBookTrService
    {
        private TemplateContext context;
        private IRepository repository;
        private readonly IBookTrObService iBookTrObService;

        public BookTrService(TemplateContext context,
            IHttpContextAccessor iHttpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IBookTrObService iBookTrObService
            ) : base(iHttpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iBookTrObService = iBookTrObService;
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task EditBook(ReqAddEditBookObj req)
        {
            if (req.StockAvailable <= 0)
            {
                throw new Exception("StockAvailable must be greater than 0");
            }

            if (req.PublishDate.Date > DateTime.Now.Date)
            {
                throw new Exception("Publish date cannot be greater than today");
            }

            // 1️⃣ Get the ORIGINAL book by ID
            ReqByIdObj reqById = new ReqByIdObj() { Id = req.BookId };
            Book originalBook = await iBookTrObService.GetBookById(reqById);

            if (originalBook == null)
            {
                throw new Exception("Book not found");
            }

            // 2️⃣ Check duplicate (EXCLUDE current book)
            ReqByTitleAndAuthorObj reqByTitleAndAuthor = new ReqByTitleAndAuthorObj()
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName
            };

            Book duplicateBook = await iBookTrObService.GetBookByTitleAndAuthor(reqByTitleAndAuthor);

            if (duplicateBook != null && duplicateBook.BookId != req.BookId)
            {
                throw new Exception("Combination of Title and Author already exists");
            }

            originalBook.BookTitle = req.BookTitle;
            originalBook.BookAuthorName = req.BookAuthorName;
            originalBook.BookCategory = req.BookCategory;
            originalBook.BookPublisher = req.BookPublisher;
            originalBook.StockAvailable = req.StockAvailable;
            originalBook.PublishDate = req.PublishDate;

            await repository.SaveChangesAsync();
        }

        [Decorate(typeof(TransactionHandler))]
        public async Task AddBook(ReqAddEditBookObj req)
        {
            if (req.StockAvailable <= 0)
            {
                throw new Exception("StockAvailable must be greater than 0");
            }

            if (req.PublishDate.Date > DateTime.Now.Date)
            {
                throw new Exception("Publish date cannot be greater than today");
            }

            //req.BookTitle = req.BookTitle.Trim().ToLower();
            //req.BookAuthorName = req.BookAuthorName.Trim().ToLower();

            ReqByTitleAndAuthorObj reqByTitleAndAuthorbj = new ReqByTitleAndAuthorObj()
            {
                BookTitle = req.BookTitle,
                BookAuthorName = req.BookAuthorName
            };

            Book currentBook = iBookTrObService.GetBookByTitleAndAuthor(reqByTitleAndAuthorbj).Result;
            //Book originalBook = await iBookTrObService.GetBookById();

            if (currentBook != null)
            {
                throw new Exception("Combination of Title and Author already exists");

            }
            else
            {
                Book newBook = new Book()
                {
                    BookTitle = req.BookTitle,
                    BookAuthorName = req.BookAuthorName,
                    BookPublisher = req.BookPublisher,
                    StockAvailable = req.StockAvailable,
                    BookCategory = req.BookCategory,
                    PublishDate = req.PublishDate

                };
                await repository.AddAsync(newBook);
            }
            await repository.SaveChangesAsync();

        }

        [Decorate(typeof(TransactionHandler))]
        public async Task DeleteBook(ReqByIdObj req)
        {
            // Find product by code
            Book currentBook = await iBookTrObService.GetBookById(req);

            // If product not found → throw error
            if (currentBook == null)
            {
                throw new Exception("Book not found");
            }

            // Delete product
            repository.Remove(currentBook);

            // Save changes
            await repository.SaveChangesAsync();
        }
    }
}
