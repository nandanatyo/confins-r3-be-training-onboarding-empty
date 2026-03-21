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
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanTrService iLoanTrService;
        private readonly ILoanTrObService iLoanTrObService;

        public LoanController(
            ILoanTrService iLoanTrService,
            ILoanTrObService iLoanTrObService)
        {
            this.iLoanTrService = iLoanTrService;
            this.iLoanTrObService = iLoanTrObService;
        }

        // ===================== ADD EDIT RANGE =====================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditLoan(ReqAddEditLoanObj req)
        {
            await iLoanTrService.AddEditRange(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        // ===================== DELETE =====================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan(ReqByNoObj req)
        {
            await iLoanTrService.DeleteRange(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        // ===================== GET BY LOAN NO =====================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetByLoanNo(ReqByNoObj req)
        {
            ResLoanObj result = await iLoanTrObService.GetByLoanNo(req);
            return new JsonResult(result);
        }

        // ===================== GET ALL =====================
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllLoan()
        {
            var result = await iLoanTrObService.GetAll();
            return new JsonResult(result);
        }

        // ===================== RETURN BOOK =====================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnLoan(ReqReturnLoanObj req)
        {
            await iLoanTrService.ReturnLoan(req);
            return new JsonResult(new ResponseSuccesObj());
        }
    }
}