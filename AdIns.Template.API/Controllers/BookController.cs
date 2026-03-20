using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.DTO.Response.Book;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly IBookTrService iBookTrService;
        private readonly IBookTrObService iBookTrObService;

        public BookController(IBookTrService iBookTrService, IBookTrObService iBookTrObService)
        {
            this.iBookTrObService = iBookTrObService;
            this.iBookTrService = iBookTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditBook(ReqAddEditBookObj req)
        {
            await iBookTrService.AddEditBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DelBook(ReqByIdObj req)
        {
            await iBookTrService.DelBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetBookByBookId(ReqByIdObj req)
        {
            ResBookObj newBook = await iBookTrObService.GetBookByBookId(req);
            return new JsonResult(newBook);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetListAllBook()
        {
            var newBook = await iBookTrObService.GetListAllBook();
            return new JsonResult(newBook);
        }

    }
}
