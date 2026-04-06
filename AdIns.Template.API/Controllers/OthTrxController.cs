using AdIns.Core.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.DTO.Response.OthTrx;
using AdIns.Template.DTO.Request.OthTrx;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class OthTrxController : ControllerBase
    {
        private readonly IOthTrxTrService _service;

        public OthTrxController(IOthTrxTrService _service)
        {
            this._service = _service;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOtherTransaction(ReqAddOthTrxObj request)
        {
            ResOthTrxObj res = await _service.AddOtherTransaction(request);
            return new JsonResult(res);
        }
    }
}
