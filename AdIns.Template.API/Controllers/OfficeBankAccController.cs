using AdIns.Core.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
using AdIns.Template.DTO.Request.Generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class OfficeBankAccController : ControllerBase
    {
        private readonly IOfficeBankAccTrObService _obService;
        private readonly IOfficeBankAccTrService _service;

        public OfficeBankAccController(IOfficeBankAccTrObService _obService, IOfficeBankAccTrService _service)
        {
            this._obService = _obService;
            this._service = _service;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOfficeBankAcc(ReqAddEditOfficeBankAccObj request)
        {
            ResOfficeBankAccObj res = await _service.AddEditOfficeBankAcc(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeBankAcc(ReqByIdObj request)
        {
            ResOfficeBankAccObj res = await _obService.GetOfficeBankAccObjByOfficeBankAccId(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeBankAccDropdown(ReqByCodeObj request)
        {
            ResListOfficeBankAccObj res = await _obService.GetOfficeBankAccDropdownByAccountType(request);
            return new JsonResult(res);
        }
    }
}
