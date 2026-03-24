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


        // GET EMPLOYEE BY ID
        [HttpPost("GetEmployeeByEmployeeId")]
        [ValidateDTO]
        [AllowAnonymous]
        public async Task<ActionResult<Employee>> GetEmployeeByEmployeeId(ReqByIdObj req)
        {
            var response = await iEmployeeTrObService.GetEmployeeByEmployeeId(req.id);
            return Ok(response);
        }
    }
}