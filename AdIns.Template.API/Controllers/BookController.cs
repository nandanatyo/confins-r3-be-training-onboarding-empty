using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookTrService iBookTrService;
        private readonly IBookTrObService iBookTrObService;

        public BookController(IBookTrService iBookTrService, IBookTrObService iBookTrObService)
        {
            this.iBookTrService = iBookTrService;
            this.iBookTrObService = iBookTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBooks()
        {
            var result = await iBookTrObService.GetAllBooks();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> AddBook(ReqAddBookObj req)
        {
            var result = await iBookTrService.AddBook(req);
            return Ok(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookById(ReqByIdObj req)
        {
            var result = await iBookTrObService.GetBookById(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditBook(ReqEditBookObj req)
        {
            var result = await iBookTrService.EditBook(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteBook(ReqGetByIdObj req)
        {
            await iBookTrService.DeleteBook(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}