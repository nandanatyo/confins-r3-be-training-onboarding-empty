using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Cust;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookTrObService iBookTrObService;
        private readonly IBookTrService iBookTrService;

        public BookController(IBookTrObService iBookTrObService, IBookTrService iBookTrService)
        {
            this.iBookTrObService = iBookTrObService;
            this.iBookTrService = iBookTrService;
        }

        // ADD OR EDIT BOOK
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> AddEditBook(ReqAddEditBookObj req)
        {
            var book = await iBookTrService.AddEditBook(req);
            return Ok(book);
        }

        // DELETE BOOK
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> DeleteBook(ReqDeleteBookObj req)
        {
            await iBookTrService.DeleteBookById(req);
            return Ok(new ResponseSuccessObj());
        }

        // GET BOOK BY ID
        [HttpPost("GetBookById")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResBookObj>> GetBookById(ReqByIdObj req)
        {
            var res = await iBookTrObService.GetBookByBookId(req.Id);
            return Ok(res);
        }

        // GET ALL BOOKS
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<ActionResult<ResListBookObj>> GetAllBooks()
        {
            var response = await iBookTrObService.GetAllBooks();
            return Ok(response);
        }
    }
}