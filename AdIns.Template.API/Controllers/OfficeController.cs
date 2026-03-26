using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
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
        public OfficeController(IOfficeTrObService iOfficeTrObService)
        {
            this.iOfficeTrObService = iOfficeTrObService;

        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListEmployeeByOfficeId(ReqByIdObj req)
        {
            ResListEmployeeByOfficeObj response = iOfficeTrObService.GetListEmployeeByOfficeId(req).Result;

            return new JsonResult(response);

        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllChildOffices(ReqByIdObj req)
        {

            ResListOfficeObj response = iOfficeTrObService.GetAllChildOffices(req).Result;

            return new JsonResult(response);
        }
    }
}