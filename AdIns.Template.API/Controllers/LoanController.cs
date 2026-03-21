using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Loan;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Loan;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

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
                ListLoanDetail = loan.LoanDetails.Select(detail => new ResLoanDetailObj
                {
                    LoanDetailId = detail.LoanDetailId,
                    BookId = detail.BookId,
                    LoanHeaderId = detail.LoanHeaderId,
                    BookTitle = detail.Books != null ? detail.Books.BookTitle : "",
                    BookAuthorName = detail.Books != null ? detail.Books.BookAuthorName : ""
                }).ToList()
            };

            return new JsonResult(res);
        }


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
