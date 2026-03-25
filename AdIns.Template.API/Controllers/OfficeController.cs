using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Response.RefTaxScheme;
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

        public async Task<JsonResult> AddOffice(ReqAddOfficeObj req)
        {
            await iOfficeTrService.AddOffice(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> UpdOffice(ReqUpdOfficeObj req)
        {
            await iOfficeTrService.UpdOffice(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetListOfficeParent()
        {
            ResListOfficeParentObj res = await iOfficeTrObService.GetListOfficeParent();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetListOfficeMemberByParentCode(ReqByCodeObj req)
        {
            ResListOfficeObj res = await iOfficeTrObService.GetListOfficeMemberByParentCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetDataOfficeByCode(ReqByCodeObj req)
        {
            ResOfficeObj res = await iOfficeTrObService.GetDataOfficeByCode(req);
            return new JsonResult(res);
        }
    }
}
