using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public EmployeeController(IEmployeeTrService iEmployeeTrService, IEmployeeTrObService iEmployeeTrObService)
        {
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
        }


        // ADD OR EDIT EMPLOYEE
        [HttpPost("AddEditEmployee")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseSuccessObj>> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            await iEmployeeTrService.AddEditEmployee(req);
            return Ok(new ResponseSuccessObj());
        }


        // GET ALL EMPLOYEES
        [HttpPost("GetAllEmployees")]
        [AllowAnonymous]
        public async Task<ActionResult<ResListEmployeeObj>> GetAllEmployees ()
        {
            var response = await iEmployeeTrObService.GetAllEmployees();
            return Ok(response);
        }


        // GET EMPLOYEE BY EMPLOYEE ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeId(ReqByIdObj req)
        {
            Employee employee = await iEmployeeTrObService.GetEmployeeByEmployeeId(req);

            if (employee == null)
            {
                throw new Exception("Employee data not found");
            }

            ResEmployeeObj res = new ResEmployeeObj()
            {
                EmployeeId = employee.EmployeeId,
                EmployeeName= employee.EmployeeName,
                IsMarried = employee.IsMarried,
                JoinDt = employee.JoinDt,
                EmployeePhoneNumber = employee.EmployeePhoneNumber,
                KtpNo = employee.KtpNo,
                Gender = employee.Gender,
                EmployeeAddress = employee.EmployeeAddress,
                RefZipcodeId = employee.RefZipcodeId,
                ContractStatus = employee.ContractStatus,
                EmployeeStatus = employee.EmployeeStatus,
                AssignedStatus = employee.AssignedStatus,
            };
            return new JsonResult(res);
        }


        // GET EMPLOYEE BY OFFICE ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByOfficeId(ReqByIdObj req)
        {
            var response = await iEmployeeTrObService.GetEmployeeByOfficeId(req);
            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeDetailByEmployeeId(ReqByIdObj req)
        {
            ResEmployeeObj response = await iEmployeeTrObService.GetEmployeeDetailByEmployeeId(req);
            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetLastHistoryByEmployeeId(ReqByIdObj req)
        {
            EmployeeHistory response = await iEmployeeTrObService.GetLastHistoryByEmployeeId(req);
            return new JsonResult(response);
        }
    }
}