using AdIns.Core.Filter;
using AdIns.Template.DTO.Req.Book;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookTrService iBookTrService;
        private readonly IBookTrObService iBookTrObService;
        public BookController(IBookTrService iBookTrService,
            IBookTrObService iBookTrObService)
        {
            this.iBookTrObService = iBookTrObService;
            this.iBookTrService = iBookTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddBook
            (ReqAddEditBookObj request)
        {
            await iBookTrService.AddBook(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> EditBook
            (ReqAddEditBookObj request)
        {
            await iBookTrService.EditBook(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteBook
            (ReqByIdObj request)
        {
            await iBookTrService.DeleteBook(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetBookByTitleAndAuthor
            (ReqByTitleAndAuthorObj request)
        {
            await iBookTrObService.GetBookByTitleAndAuthor(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetBookById
            (ReqByIdObj request)
        {
            await iBookTrObService.GetBookById(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
