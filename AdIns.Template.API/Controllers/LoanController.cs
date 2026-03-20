using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.LoanHeader;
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
    public class LoanController : Controller
    {
        private readonly ILoanTrObService iLoanTrObService;
        private readonly ILoanTrService iLoanTrService;

        public LoanController(
            ILoanTrObService iLoanTrObService,
            ILoanTrService iLoanTrService)
        {
            this.iLoanTrObService = iLoanTrObService;
            this.iLoanTrService = iLoanTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddLoan(ReqAddLoanHeader req)
        {
            await iLoanTrService.AddLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditLoan(ReqEditLoanHeader req)
        {
            await iLoanTrService.EditLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnLoan(ReqReturnLoanHeader req)
        {
            await iLoanTrService.ReturnLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoanRange(ReqDeleteLoanHeaderRange req)
        {
            await iLoanTrService.DeleteLoanRange(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllLoan()
        {
            var res = await iLoanTrObService.GetAllLoan();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanById(ReqByIdObj req)
        {
            var res = await iLoanTrObService.GetLoanById(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanByNo(ReqByCodeObj req)
        {
            var res = await iLoanTrObService.GetLoanByNo(req);
            return new JsonResult(res);
        }
    }
}