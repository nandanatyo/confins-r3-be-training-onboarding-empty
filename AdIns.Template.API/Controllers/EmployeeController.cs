using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Generic;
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
        private readonly IEmployeeTrService iEmployeeTrService;
        private readonly IEmployeeTrObService iEmployeeTrObService;
        public EmployeeController(IEmployeeTrService iEmployeeTrService, IEmployeeTrObService iEmployeeTrObService)
        {
            
            this.iEmployeeTrService = iEmployeeTrService;
            this.iEmployeeTrObService = iEmployeeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditEmployee
            (ReqAddEditEmployeeObj request)
        {
            await iEmployeeTrService.AddEditEmployee(request);
            return new JsonResult(new ResponseSuccessObj());
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeById(ReqByIdObj req)
        {
            ResEmployeeAndFamilyObj response = iEmployeeTrObService.GetEmployeeById(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> RemoveEmployeeFromOffice(ReqByCodeObj req)
        {
            Employee response = await iEmployeeTrService.RemoveEmployeeFromOffice(req);
            return new JsonResult(response);
        }

    }
}