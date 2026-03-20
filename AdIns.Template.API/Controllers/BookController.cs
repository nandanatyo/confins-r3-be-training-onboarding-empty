using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.Generic;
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

        public BookController(IBookTrService iBookTrService, IBookTrObService iBookTrObService)
        {
            this.iBookTrService = iBookTrService;
            this.iBookTrObService = iBookTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookByBookId(ReqByIdObj request)
        {
            ResBookObj res = await iBookTrObService.GetBookObjByBookId(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditBook(ReqAddEditBookObj request)
        {
            Book res = await iBookTrService.AddEditBook(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteBook(ReqByIdObj request)
        {
            await iBookTrService.DeleteBook(request);
            return new JsonResult(new ResSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetBookListByLoanNo(ReqByStringObj request)
        {
            ResListBookObj res = await iBookTrObService.GetBookListObjByLoanNo(request);
            return new JsonResult(res);
        }
    }
}
