using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Generic;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")] 
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;

        public EmployeeController(
            IEmployeeTrObService iEmployeeTrObService,
            IEmployeeTrService iEmployeeTrService)
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            await iEmployeeTrService.AddEditEmployee(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByCodeObj req)
        {
            await iEmployeeTrService.ResignEmployeeByEmployeeCode(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            var response = await iEmployeeTrObService.GetEmployeeByEmployeeCode(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployeeByOfficeId(ReqByIdObj req)
        {
            var response = await iEmployeeTrObService.GetAllEmployeeByOfficeId(req);
            return new JsonResult(response);
        }
    }
}