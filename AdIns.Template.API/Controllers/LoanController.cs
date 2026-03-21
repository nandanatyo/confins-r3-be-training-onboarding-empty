using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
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
    [Route("x{X-Version:apiVersion}/[controller]")]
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

        // GET ALL
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllLoan()
        {
            var res = await iLoanTrObService.GetAllLoan();
            return new JsonResult(res);
        }

        // GET BY ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanById(ReqByIdObj req)
        {
            var res = await iLoanTrObService.GetLoanById(req);
            return new JsonResult(res);
        }

        // ADD EDIT
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditLoan(ReqAddEditLoanObj req)
        {
            await iLoanTrService.AddEditLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // DELETE
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoan(ReqByIdObj req)
        {
            await iLoanTrService.DeleteLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        //RANGE
        [Route("[action]")]
        [HttpPost]
        public async Task<JsonResult> AddEditLoanRange(ReqAddEditLoanRangeObj req)
        {
            await iLoanTrService.AddEditLoanRange(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}