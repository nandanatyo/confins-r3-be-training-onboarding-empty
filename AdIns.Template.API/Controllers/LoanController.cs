using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiController]
    [Route("v{version:apiVersion}/[controller]")]
    public class LoanController : ControllerBase
    {
        private readonly ILoanTrService iLoanTrService;
        private readonly ILoanTrObService iLoanTrObService;

        public LoanController(ILoanTrService iLoanTrService, ILoanTrObService iLoanTrObService)
        {
            this.iLoanTrService = iLoanTrService;
            this.iLoanTrObService = iLoanTrObService;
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanByLoanNo(ReqGetLoanByLoanNoObj req)
        {
            var result = await iLoanTrObService.GetByLoanNo(req.LoanNo);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditLoan(ReqEditLoanObj req)
        {
            var result = await iLoanTrService.EditLoan(req);
            return new JsonResult(result);
        }
    }
}