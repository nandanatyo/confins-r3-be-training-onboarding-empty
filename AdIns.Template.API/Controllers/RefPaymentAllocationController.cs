using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.PaymentAllocation;
using AdIns.Template.DTO.Response.PaymentAllocation;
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
    public class RefPaymentAllocationController: ControllerBase
    {
        private readonly IRefPaymentAllocationTrService iRefPaymentAllocationTrService;
        private readonly IRefPaymentAllocationTrObService iRefPaymentAllocationTrObService;

        public RefPaymentAllocationController(IRefPaymentAllocationTrService refPaymentAllocationTrService, IRefPaymentAllocationTrObService refPaymentAllocationTrObService)
        {
            this.iRefPaymentAllocationTrService = refPaymentAllocationTrService;
            this.iRefPaymentAllocationTrObService = refPaymentAllocationTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult>AddEditRefPaymentAllocation(ReqAddEditPaymentAllocationObj request)
        {
            RefPaymentAlloc result = await iRefPaymentAllocationTrService.AddEditPaymentAllocation(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult>GetEditRefPaymentAllocationObj(ReqByIdObj request)
        {
            ResEditRefPaymentAllocationObj resullt = await iRefPaymentAllocationTrObService.GetResEditRefPaymentAllocationObjById(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
