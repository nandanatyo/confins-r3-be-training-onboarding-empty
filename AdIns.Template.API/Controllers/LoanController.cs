using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.loanheader;
using AdIns.Template.DTO.Response.generic;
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
        private readonly ILoanTrObService iLoanTrObService;
        private readonly ILoanTrService iLoanTrService;

        public LoanController(ILoanTrService iLoanTrService, ILoanTrObService iLoanTrObService)
        {
            this.iLoanTrService = iLoanTrService;
            this.iLoanTrObService = iLoanTrObService;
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
        public async Task<JsonResult> DeleteLoan(ReqDeleteLoanObj req)
        {
            await iLoanTrService.DeleteLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
