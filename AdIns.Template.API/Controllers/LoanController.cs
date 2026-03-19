using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanTrService iLoanTrService;

        public LoanController(ILoanTrService iLoanTrService)
        {
            this.iLoanTrService = iLoanTrService;
        }

        [HttpPost("AddLoan")]
        [ValidateDTO]
        public async Task<IActionResult> AddLoan(ReqAddLoanObj req)
        {
            var result = await iLoanTrService.AddLoan(req);
            return Ok(result);
        }

        [HttpPost("ReturnLoan")]
        [ValidateDTO]
        public async Task<IActionResult> ReturnLoan(ReqReturnLoanObj req)
        {
            var result = await iLoanTrService.ReturnLoan(req);
            return Ok(result);
        }

        [HttpPost("DeleteLoan")]
        [ValidateDTO]
        public async Task<IActionResult> DeleteLoan(ReqGetByIdObj req)
        {
            await iLoanTrService.DeleteLoan(req);
            return Ok(new ResponseSuccessObj());
        }
    }
}