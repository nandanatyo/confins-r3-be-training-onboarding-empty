using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddBook(ReqAddBookObj request)
        {
            ResBookObj book = await iBookTrService.AddBook(request);
            return new JsonResult(book);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditBook(ReqEditBookObj request)
        {
            ResBookObj book = await iBookTrService.EditBook(request);
            return new JsonResult(book);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteBook(ReqByIdObj request)
        {
            await iBookTrService.DeleteBook(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBooks()
        {
            List<ResBookObj> books = await iBookTrObService.GetAllBooks();
            return new JsonResult(books);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookByBookTitle(ReqByTitleObj request)
        {
            ResBookObj book = await iBookTrObService.GetBookByBookTitleDisplay(request);
            return new JsonResult(book);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookByBookId(ReqByIdObj request)
        {
            ResBookObj book = await iBookTrObService.GetBookByBookIdDisplay(request);
            return new JsonResult(book);
        }
    }
}
