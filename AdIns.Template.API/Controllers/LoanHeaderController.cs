using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.LoanHeader;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.LoanHeader;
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
    public class LoanHeaderController : ControllerBase
    {
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;
        private readonly ILoanHeaderTrService iLoanHeaderTrService;

        public LoanHeaderController(ILoanHeaderTrObService iLoanHeaderTrObService, ILoanHeaderTrService iLoanHeaderTrService)
        {
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
            this.iLoanHeaderTrService = iLoanHeaderTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetDetailLoanHeaderByNo(ReqByCodeObj req)
        {
            ResLoanHeaderObj res = await iLoanHeaderTrObService.GetDetailLoanHeaderByNo(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddLoan(ReqLoanHeaderObj req)
        {
            await iLoanHeaderTrService.AddLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> ReturnLoan(ReqReturnLoanHeaderObj req)
        {
            await iLoanHeaderTrService.ReturnLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DelLoan(ReqByCodeObj req)
        {
            await iLoanHeaderTrService.DelLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
