using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Office;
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
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IOfficeTrService iOfficeTrService;
        public OfficeController(IOfficeTrObService iOfficeTrObService,
            IOfficeTrService iOfficeTrService)
        {
            this.iOfficeTrObService = iOfficeTrObService;
            this.iOfficeTrService = iOfficeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllChildOffices(ReqByCodeObj request)
        {
            ResListOfficeMemberObj childOffices = await iOfficeTrObService.GetAllChildOffices(request);
            return new JsonResult(childOffices);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllParentOffices()
        {
            ResListOfficeParentObj parentOffices = await iOfficeTrObService.GetAllParentOffices();
            return new JsonResult(parentOffices);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeByOfficeCode(ReqByCodeObj request)
        {
            ResOfficeAndEmployeeDetailsObj office = await iOfficeTrObService.GetOfficeByOfficeCodeDisplay(request);
            return new JsonResult(office);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOffice(ReqAddOfficeObj request)
        {
            ResOfficeObj office = await iOfficeTrService.AddOffice(request);
            return new JsonResult(office);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOffice(ReqEditOfficeObj request)
        {
            ResOfficeObj office = await iOfficeTrService.EditOffice(request);
            return new JsonResult(office);
        }
    }
}
