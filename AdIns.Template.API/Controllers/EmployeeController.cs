using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Response.Employee;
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
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;

        public EmployeeController(
            IEmployeeTrService iEmployeeTrService,
            IEmployeeTrObService iEmployeeTrObService)
        {
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        // ADD EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEmployee(ReqAddEmployeeObj req)
        {
            var result = await iEmployeeTrService.AddEmployee(req);
            return new JsonResult(result);
        }

        // EDIT EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditEmployee(ReqEditEmployeeObj req)
        {
            await iEmployeeTrService.EditEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // GET EMPLOYEE BY ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeById(ReqGetByIdObj req)
        {
            var data = await iEmployeeTrObService.GetEmployeeById(req);

            if (data == null)
            {
                return new JsonResult(new { message = "Employee not found" })
                {
                    StatusCode = 404
                };
            }

            return new JsonResult(data);
        }

        // GET ALL EMPLOYEE
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployee()
        {
            var list = await iEmployeeTrObService.GetAllEmployee();
            return new JsonResult(list);
        }
    }
}