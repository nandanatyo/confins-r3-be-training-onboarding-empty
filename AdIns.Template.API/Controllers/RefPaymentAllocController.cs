using AdIns.Core.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.RefPaymentAlloc;
using AdIns.Template.DTO.Response.RefPaymentAlloc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class RefPaymentAllocController : ControllerBase
    {
        private readonly IRefPaymentAllocTrObService _obService;
        private readonly IRefPaymentAllocTrService _service;

        public RefPaymentAllocController(IRefPaymentAllocTrObService _obService, IRefPaymentAllocTrService _service)
        {
            this._obService = _obService;
            this._service = _service;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefPaymentAlloc(ReqAddEditRefPaymentAllocObj request)
        {
            ResRefPaymentAllocObj res = await _service.AddEditRefPaymentAlloc(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefPaymentAlloc(ReqByIdObj request)
        {
            ResRefPaymentAllocObj res = await _obService.GetRefPaymentAllocObjByRefPaymentAllocId(request);
            return new JsonResult(res);
        }
    }
}
