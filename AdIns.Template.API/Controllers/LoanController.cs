using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Loan;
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

        public async Task<JsonResult> AddEditLoanHeaderAndLoanDetail(ReqAddEditLoanHeaderAndLoanDetailObj req)
        {
            await iLoanTrService.AddEditLoanHeaderAndLoanDetail(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteLoanHeaderAndLoanDetail(ReqByNoObj req)
        {
            await iLoanTrService.DeleteLoanHeaderAndLoanDetail(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetLoanHeaderAndLoanDetailByNo(ReqByNoObj req)
        {
            ResLoanHeaderAndLoanDetailObj res = await iLoanTrObService.GetLoanHeaderAndLoanDetailByNo(req);
            return new JsonResult(res);
        }

    }
}
