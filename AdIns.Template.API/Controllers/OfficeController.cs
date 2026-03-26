using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.General;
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
    public class OfficeController : Controller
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
        public async Task<JsonResult> GetOfficeById(ReqByIdObj req)
        {
            var res = await iOfficeTrObService.GetOfficeById(req.id);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllParentOffices()
        {
            var res = await iOfficeTrObService.GetAllParentOffices();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllChildOffices(ReqByIdObj request)
        {
            ResListOfficeMemberObj childOffices = await iOfficeTrObService.GetAllChildOffices(request);
            return new JsonResult(childOffices);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployeesInOffice(ReqByIdObj request)
        {
            ResListEmployeeInOfficeObj employees = await iOfficeTrObService.GetAllEmployeesInOffice(request);
            return new JsonResult(employees);
        }
    }
}
