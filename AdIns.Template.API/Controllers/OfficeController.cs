using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Generic;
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

        public async Task<JsonResult> GetAllOffice()
        {
            ResAllOfficeObj res = iOfficeTrObService.GetAllOffice().Result;
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOfficeWithMainBranch(ReqByBoolObj req)
        {
            ResAllOfficeObj res = await iOfficeTrObService.GetOfficeWithMainBranch(req);
            return new JsonResult(res);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOfficeByOfficeParentCode(ReqByCodeObj req)
        {
            ResAllOfficeObj res = await iOfficeTrObService.GetOfficeByOfficeParentCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOfficeByOfficeId(ReqByIdObj req)
        {
            ResOfficeObj res = await iOfficeTrObService.GetOfficeByOfficeId(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOfficeByOfficeCode(ReqByCodeObj req)
        {
            ResOfficeObj res = await iOfficeTrObService.GetOfficeByOfficeCode(req);
            return new JsonResult(res);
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
    }
}
