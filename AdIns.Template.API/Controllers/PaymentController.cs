using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Guest;
using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        public IPaymentTrService iPaymentTrService;

        public PaymentController(IPaymentTrService iPaymentTrService)
        {
            this.iPaymentTrService = iPaymentTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ReservationPayment(ReqPaymentObj request)
        {
            await this.iPaymentTrService.ReservationPayment(request);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
