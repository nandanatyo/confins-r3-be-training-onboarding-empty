using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Integration;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrObService _employeeTrObService;
        private readonly IEmployeeTrService _employeeTrService;

        public EmployeeController(IEmployeeTrObService employeeTrObService, IEmployeeTrService employeeTrService)
        {
            this._employeeTrObService = employeeTrObService;
            this._employeeTrService = employeeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeObjByEmployeeCode(ReqByCodeObj request)
        {
            ResEmployeeObj res = await _employeeTrObService.GetEmployeeObjByEmployeeCode(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListEmployeeObjByOfficeCode(ReqByCodeObj request)
        {
            ResListEmployeeOfficeViewObj res = await _employeeTrObService.GetListEmployeeObjByOfficeCode(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj request)
        {
            Employee res = await _employeeTrService.AddEditEmployee(request);
            if (string.IsNullOrWhiteSpace(request.EmployeeCode)){
                await AddAttendance(new ReqAddAttendanceObj
                {
                    RequestDateTime = request.RequestDateTime,
                    RowVersion = request.RowVersion,
                    EmployeeName = res.EmployeeName,
                    EmployeeNo = res.EmployeeCode
                });
            }
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task AddAttendance(ReqAddAttendanceObj request)
        {
            await _employeeTrService.AddAttendance(request);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task DeleteAttendance(ReqDeleteAttendanceObj request)
        {
            await _employeeTrService.DeleteAttendance(request);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task Resign(ReqByCodeObj request)
        {
            await _employeeTrService.Resign(request);
        }
    }
}
