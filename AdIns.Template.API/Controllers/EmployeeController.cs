using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.Generic;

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
            var result = await iEmployeeTrService.AddEditEmployee(req);

            return new JsonResult(new
            {
                Success = true,
                Message = "Employee saved successfully!",
                Data = result
            });
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByCodeObj req)
        {
            await iEmployeeTrService.ResignEmployeeByEmployeeCode(req);

            return new JsonResult(new { Success = true, Message = "Employee resigned successfully" });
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
    }
}