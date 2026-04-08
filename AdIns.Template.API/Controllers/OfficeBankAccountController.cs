using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.OfficeBankAcc;
using AdIns.Template.DTO.Response.OfficeBankAcc;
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
    public class OfficeBankAccountController : ControllerBase
    {
        private readonly IOfficeBankAccountTrObService iOfficeBankAccountTrObService;
        private readonly IOfficeBankAccountTrService iOfficeBankAccountTrService;

        public OfficeBankAccountController(IOfficeBankAccountTrService officeBankAccountTrService, IOfficeBankAccountTrObService officeBankAccountTrObService)
        {
            this.iOfficeBankAccountTrService = officeBankAccountTrService;
            this.iOfficeBankAccountTrObService = officeBankAccountTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOfficeBankAccount(ReqAddEditOfficeBankAccObj request)
        {
            OfficeBankAcc officeBankAcc = await iOfficeBankAccountTrService.AddEditOfficeBankAcc(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEditOfficeBankAccountObj(ReqByIdObj request)
        {
            ResEditOfficeBankAccObj result = await iOfficeBankAccountTrObService.GetEditOfficeBankAccObjById(request);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllOfficeBankAccountType()
        {
            ResListOfficeBankAccountTypeObj result = await iOfficeBankAccountTrObService.GetAllOfficeBankAccountType();
            return new JsonResult(result);
        }
    }
}
