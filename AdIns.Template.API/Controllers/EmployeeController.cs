using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Generic;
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
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;

        public EmployeeController(IEmployeeTrObService iEmployeeTrObService, IEmployeeTrService iEmployeeTrService)
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEmployee(ReqAddEmployeeObj req)
        {
            await iEmployeeTrService.AddEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> UpdEmployee(ReqUpdEmployeeObj req)
        {
            await iEmployeeTrService.UpdEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeAndEmployeFamilyByCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeAndEmployeFamilyByCode(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetListEmployeeByOfficeCode(ReqByCodeObj req)
        {
            ResListEmployeeObj res = await iEmployeeTrObService.GetListEmployeeByOfficeCode(req);
            return new JsonResult(res);
        }
    }
}
