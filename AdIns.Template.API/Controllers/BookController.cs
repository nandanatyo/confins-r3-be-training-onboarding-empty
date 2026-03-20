using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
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

        public BookController(IBookTrObService bookTrObService, IBookTrService iBookTrService)
        {
            this.iBookTrService = iBookTrService;
            this.iBookTrObService = bookTrObService;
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
        public async Task<JsonResult> DeleteBook(ReqDeleteBookObj req)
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
            Book res = await iBookTrObService.GetBookByBookId(req);
            return new JsonResult(res);
        }
    }
}
