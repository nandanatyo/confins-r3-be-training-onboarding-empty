using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.office;
using AdIns.Template.DTO.response.generic;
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
        private readonly IOfficeTrObService iOfficeTrObervice;

        public OfficeController(IOfficeTrService iOfficeTrService, IOfficeTrObService iOfficeTrObervice)
        {
            this.iOfficeTrService = iOfficeTrService;
            this.iOfficeTrObervice = iOfficeTrObervice;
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
    }
}
