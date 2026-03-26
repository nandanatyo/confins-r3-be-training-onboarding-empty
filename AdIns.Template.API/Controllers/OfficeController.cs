using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.request.office;
using AdIns.Template.DTO.response.generic;
using AdIns.Template.DTO.response.office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : Controller
    {
        private readonly IOfficeTrService iOfficeTrService;
        private readonly IOfficeTrObService iOfficeTrObService;

        public OfficeController(IOfficeTrService iOfficeTrService, IOfficeTrObService iOfficeTrObService)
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
            var result = await iOfficeTrService.AddEditOffice(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetMemberOfficeByOfficeId(ReqByIdObj req)
        {
            ResListOfficeObj response = await iOfficeTrObService.GetMemberOfficeByOfficeId(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllMainBranch()
        {
            ResListOfficeObj response = await iOfficeTrObService.GetAllMainBranch();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeDetailsByOfficeId(ReqByIdObj req)
        {
            ResOfficeObj response = await iOfficeTrObService.GetOfficeDetailsByOfficeId(req);
            return new JsonResult(response);
        }
    }
}
