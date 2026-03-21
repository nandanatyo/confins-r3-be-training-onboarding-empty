using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.loan;
using AdIns.Template.DTO.Request.general;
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

        public LoanController(ILoanTrService iLoanTrService)
        {
            this.iLoanTrService = iLoanTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddLoanRange(ReqAddLoanObj req)
        {
            await iLoanTrService.AddLoanRange(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoanRange(ReqByIdObj req)
        {
            await iLoanTrService.DeleteLoanRange(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanHeaderById(ReqByIdObj req)
        {
            var response = await iLoanTrService.GetLoanHeaderById(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReturnLoan(ReqByIdObj req)
        {
            await iLoanTrService.ReturnLoan(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditLoan(ReqEditLoanObj req)
        {
            await iLoanTrService.EditLoan(req);
            // Mengembalikan ResponseSuccessObj standar AdIns
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}