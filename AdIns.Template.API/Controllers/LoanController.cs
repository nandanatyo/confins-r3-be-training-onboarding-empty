using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Book;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanTrObService iLoanTrObService;
        private readonly ILoanTrService iLoanTrService;

        public LoanController(ILoanTrService loanTrService, ILoanTrObService loanTrObService)
        {
            this.iLoanTrObService = loanTrObService;
            this.iLoanTrService = loanTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditLoan(ReqAddEditLoanHeaderObj req)
        {
            await iLoanTrService.AddEditLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan(ReqDeleteLoanHeaderObj req)
        {
            await iLoanTrService?.DeleteLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllLoan()
        {
            List<ResLoanHeaderObj> res = await iLoanTrObService.GetAllLoan();
            return new JsonResult(res);
        }
    }
}
