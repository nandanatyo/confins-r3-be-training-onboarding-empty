using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookTrObService iBookTrObService;
        private readonly IBookTrService iBookTrService;

        public BookController(IBookTrObService iBookTrObService,
            IBookTrService iBookTrService)
        {
            this.iBookTrObService = iBookTrObService;
            this.iBookTrService = iBookTrService;
        }

        // ======================
        // ADD
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddBook(ReqAddBookObj req)
        {
            await iBookTrService.AddBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // ======================
        // EDIT
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditBook(ReqBookObj req)
        {
            await iBookTrService.EditBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // ======================
        // DELETE
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteBook(ReqByIdObj req)
        {
            await iBookTrService.DeleteBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // ======================
        // GET BY ID
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookById(ReqByIdObj req)
        {
            var book = await iBookTrObService.GetBookById(req);

            ResBookObj res = new ResBookObj
            {
                BookId = book.BookId,
                BookTitle = book.BookTitle,
                BookAuthorName = book.BookAuthorName,
                BookPublisher = book.BookPublisher,
                BookCategory = book.BookCategory,
                StockAvailable = book.StockAvailable,
                PublishDate = book.PublishDate
            };

            return new JsonResult(res);
        }

        // ======================
        // GET ALL
        // ======================
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBook()
        {
            ResListBookObj response = await iBookTrObService.GetAllBook();
            return new JsonResult(response);
        }
    }
}
