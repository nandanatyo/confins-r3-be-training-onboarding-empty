using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.LoanHeader;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.LoanDetail;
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
    public class LoanController : Controller
    {
        private readonly ILoanTrService iLoanTrService;
        private readonly ILoanTrObService iLoanTrObService;
        public LoanController(ILoanTrService iLoanTrService,
            ILoanTrObService iLoanTrObService)
        {
            this.iLoanTrObService = iLoanTrObService;
            this.iLoanTrService = iLoanTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddLoanHeaderAndLoanDetail
            (ReqAddLoanDetailAndLoanHeaderObj request)
        {
            await iLoanTrService.AddLoanHeaderAndDetail(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> ReturnLoan
           (ReqByIdObj request)
        {
            await iLoanTrService.ReturnLoan(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan
           (ReqByIdObj request)
        {
            await iLoanTrService.DeleteLoan(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetLoanDetailsByLoanNo
            (ReqByNameObj request)
        {
            await iLoanTrObService.GetLoanDetailsByLoanNo(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}