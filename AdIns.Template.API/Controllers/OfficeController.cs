using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Office;
using AdIns.Template.DTO.Res.Office;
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
        
        public async Task<JsonResult> GetOfficeWithEmployeeByCode(ReqByCodeObj req)
        {
            ResOfficeWithEmployeeObj result = await iOfficeTrObService.GetOfficeWithEmployeeByCode(req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetOfficeMainBranchList()
        {
            ResListOfficeMainBranchObj result = await iOfficeTrObService.GetOfficeMainBranchList();
            return new JsonResult(result);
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

        public async Task<JsonResult> EditOffice(ReqEditOfficeObj req)
        {
            await iOfficeTrService.EditOffice(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
