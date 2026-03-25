using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrService iOfficeTrService;
        private readonly IOfficeTrObService iOfficeTrObService;

        public OfficeController(
            IOfficeTrService iOfficeTrService,
            IOfficeTrObService iOfficeTrObService)
        {
            this.iOfficeTrService = iOfficeTrService;
            this.iOfficeTrObService = iOfficeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOffice(ReqAddEditOfficeObj req)
        {
            await iOfficeTrService.AddEditOffice(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllBranchOfficeByParentId(ReqByIdObj req)
        {
            var response = await iOfficeTrObService.GetAllBranchOfficeByParentId(req);

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeByCode(ReqByCodeObj req)
        {
            var response = await iOfficeTrObService.GetOfficeByCode(req);

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllParentOffice()
        {
            var response = await iOfficeTrObService.GetAllParentOffice();

            return new JsonResult(response);
        }
    }
}