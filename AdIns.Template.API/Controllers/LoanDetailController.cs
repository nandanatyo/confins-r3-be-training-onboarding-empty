using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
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
    public class LoanDetailController : ControllerBase
    {
        private readonly ILoanDetailTrObService iLoanDetailTrObService;

        public LoanDetailController(ILoanDetailTrObService iLoanDetailTrObService)
        {
            this.iLoanDetailTrObService = iLoanDetailTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetLoanDetailByLHNo(ReqByCodeObj req)
        {
            ResLoanDetailListObj res = await iLoanDetailTrObService.GetLoanDetailByLHNo(req);
            return new JsonResult(res);
        }
    }
}
