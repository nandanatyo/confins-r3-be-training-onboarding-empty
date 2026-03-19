using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookTrService iBookTrService;

        public BookController(IBookTrService iBookTrService)
        {
            this.iBookTrService = iBookTrService;
        }

        [HttpPost("AddBook")]
        [ValidateDTO]
        public async Task<IActionResult> AddBook(ReqAddBookObj req)
        {
            var result = await iBookTrService.AddBook(req);
            return Ok(result);
        }
    }
}