using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.Loan;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.Common;
using AdIns.Template.DTO.Response.Generic;
using System.Linq;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class LoanController : ControllerBase
    {
        private readonly ILoanHeaderTrObService iLoanHeaderTrObService;
        private readonly ILoanHeaderTrService iLoanHeaderTrService;

        public LoanController(ILoanHeaderTrObService iLoanHeaderTrObService,
            ILoanHeaderTrService iLoanHeaderTrService)
        {
            this.iLoanHeaderTrObService = iLoanHeaderTrObService;
            this.iLoanHeaderTrService = iLoanHeaderTrService;
        }

        // ======================
        // ADD EDIT RANGE
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRangeLoanHeaderLoanDetail(ReqAddEditRangeLoanHeaderLoanDetailObj req)
        {
            await iLoanHeaderTrService.AddEditRangeLoanHeaderLoanDetail(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // ======================
        // DELETE
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteLoanHeaderLoanDetail(ReqByNoObj req)
        {
            await iLoanHeaderTrService.DeleteLoanHeaderLoanDetail(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // ======================
        // GET BY LOAN NO
        // ======================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLoanHeaderByLoanNo(ReqByNoObj req)
        {
            var loan = await iLoanHeaderTrObService.GetLoanHeaderByLoanNo(req);

            if (loan == null)
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new[] { $"LoanNo: {req.No}" });

            ResLoanHeaderObj res = new ResLoanHeaderObj
            {
                LoanNo = loan.LoanNo,
                BorrowerName = loan.BorrowerName,
                LoanDate = loan.LoanDate,
                LoanDueDate = loan.LoanDueDate,
                ReturnDate = loan.ReturnDate,
                Status = loan.Status,
                FineAmount = loan.FineAmount,
                ListLoanDetail = loan.LoanHeader_LoanDetails.Select(detail => new ResLoanDetailObj
                {
                    LoanDetailId = detail.LoanDetailId,
                    BookId = detail.BookId,
                    LoanHeaderId = detail.LoanHeaderId,
                    BookTitle = detail.LoanDetail_Book != null ? detail.LoanDetail_Book.BookTitle : "",
                    BookAuthorName = detail.LoanDetail_Book != null ? detail.LoanDetail_Book.BookAuthorName : ""
                }).ToList()
            };

            return new JsonResult(res);
        }

        // ======================
        // GET ALL
        // ======================
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllLoanHeader()
        {
            ResListLoanHeaderObj response = await iLoanHeaderTrObService.GetAllLoanHeader();
            return new JsonResult(response);
        }
    }
}