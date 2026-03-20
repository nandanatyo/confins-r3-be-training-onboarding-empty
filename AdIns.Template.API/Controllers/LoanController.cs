using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Book;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Loan;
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
    public class LoanController : ControllerBase
    {
        private readonly ILoanHeaderTrService iLoanHeaderTrService;
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;

        public LoanController(ILoanHeaderTrService iLoanHeaderTrService, ILoanHeaderTrObService iLoanHeaderTrObService)
        {
            this.iLoanHeaderTrService = iLoanHeaderTrService;
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditLoan(ReqAddEditLoanObj request)
        {
            LoanHeader res = await iLoanHeaderTrService.AddEditLoanHeader(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan(ReqByStringObj request)
        {
            await iLoanHeaderTrService.DeleteLoan(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanByLoanCode(ReqByStringObj request)
        {
            ResLoanHeaderWithBooksObj res = await iLoanHeaderTrObService.GetLoanDataByLoanNo(request);
            return new JsonResult(res);
        }
    }
}
