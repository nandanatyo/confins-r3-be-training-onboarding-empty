using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.DTO.Response.General;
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
    public class LoanController : ControllerBase
    {
        ILoanTrService iLoanTrService;
        ILoanTrObService iLoanTrObService;
        public LoanController(ILoanTrService iLoanTrService,
            ILoanTrObService iLoanTrObService)
        {
            this.iLoanTrService = iLoanTrService;
            this.iLoanTrObService = iLoanTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddLoan(ReqAddLoanObj request)
        {
            ResLoanObj loan = await iLoanTrService.AddLoan(request);
            return new JsonResult(loan);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnLoan(ReqEditLoanObj request)
        {
            ResLoanObj loan = await iLoanTrService.ReturnLoan(request);
            return new JsonResult(loan);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan(ReqByLoanNo request)
        {
            await iLoanTrService.DeleteLoan(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanByLoanNo(ReqByLoanNo request)
        {
            ResLoanObj loan = await iLoanTrObService.GetLoanByLoanNo(request);
            return new JsonResult(loan);
        }
    }
}
