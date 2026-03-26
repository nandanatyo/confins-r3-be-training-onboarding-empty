using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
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
        public EmployeeController(IEmployeeTrService iEmployeeTrService,
            IEmployeeTrObService iEmployeeTrObService)
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEmployee(ReqAddEmployeeObj request)
        {
            ResEmployeeObj employee = await iEmployeeTrService.AddEmployee(request);
            return new JsonResult(employee);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditEmployee(ReqEditEmployeeObj request)
        {
            ResEmployeeObj employee = await iEmployeeTrService.EditEmployee(request);
            return new JsonResult(employee);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EmployeeResign(ReqDeleteAttendanceObj request)
        {
            await iEmployeeTrService.HandleEmployeeResign(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployees()
        {
            List<ResEmployeeObj> employees = await iEmployeeTrObService.GetAllEmployees();
            return new JsonResult(employees);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj request)
        {
            ResEmployeeObj employee = await iEmployeeTrObService.GetEmployeeByEmployeeCodeDisplay(request);
            return new JsonResult(employee);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployeesInOffice(ReqByCodeObj request)
        {
            ResListEmployeeInOfficeObj employees = await iEmployeeTrObService.GetAllEmployeesInOffice(request);
            return new JsonResult(employees);
        }
    }
}
