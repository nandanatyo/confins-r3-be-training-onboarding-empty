using AdIns.Core.Filter;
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
        private readonly IBookTrService iBookTrService;
        private readonly IBookTrObService iBookTrObService;

        public BookController(
            IBookTrService iBookTrService,
            IBookTrObService iBookTrObService)
        {
            this.iBookTrService = iBookTrService;
            this.iBookTrObService = iBookTrObService;
        }

        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditBook(ReqAddEditBookObj req)
        {
            await iBookTrService.AddEditBook(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteBook(ReqByIdObj req)
        {
            await iBookTrService.DeleteBook(req); 
            return new JsonResult(new ResponseSuccesObj());
        }

        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookById(ReqByIdObj req)
        {
            ResBookObj result = await iBookTrObService.GetBookById(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBookCategory()
        {
            ResBookCategoryListObj result = await iBookTrObService.GetAllBookCategory();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBook()
        {
            ResBookListObj result = await iBookTrObService.GetAllBook();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookByLoanNo(ReqByNoObj req)
        {
            ResBookListObj result = await iBookTrObService.GetAllBook();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetDdlBook()
        {
            ResDdlBookListObj result = await iBookTrObService.GetDdlBook();
            return new JsonResult(result);
        }

    }
}