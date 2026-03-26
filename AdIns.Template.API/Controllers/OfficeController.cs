using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Google.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IOfficeTrService iOfficeTrService;

        public OfficeController(IOfficeTrObService iOfficeTrObService, IOfficeTrService iOfficeTrService)
        {
            this.iOfficeTrObService = iOfficeTrObService;
            this.iOfficeTrService = iOfficeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllMainOffice(long? excludeId)
        {
            var result = await iOfficeTrObService.GetAllMainOffice(excludeId);

            return new JsonResult(new ResMainOfficeListObj
            {
                ListMainOffice = result
            });
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOffice(ReqAddEditOfficeObj request)
        {
            await iOfficeTrService.AddEditOffice(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeWithBranchAndEmployeeByCode(ReqGetOfficeByOfficeCode request)
        {
            ResOfficeWithBranchAndEmployeeObj result = await iOfficeTrObService.GetOfficeWithBranchAndEmployeeByCode(request);

            return new JsonResult(result);
        }
    }
}
