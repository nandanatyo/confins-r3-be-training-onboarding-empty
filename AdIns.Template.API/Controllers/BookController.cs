using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.book;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly IBookTrService iBookTrService;

        public BookController(IBookTrService iBookTrService)
        {
            this.iBookTrService = iBookTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Add(ReqAddBookObj req)
        {
            await iBookTrService.AddBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Edit(ReqEditBookObj req)
        {
            await iBookTrService.EditBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }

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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookByBookId(ReqByIdObj req)
        {
            Book response = await iBookTrService.GetBookByBookId(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllBookTitle()
        {
            var result = await iBookTrService.GetAllBookTitle();
            return Ok(new { ListBook = result });
        }
    }
}
