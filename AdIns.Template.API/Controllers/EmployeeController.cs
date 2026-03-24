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
    public class EmployeeController : Controller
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

        public async Task<JsonResult> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndFamilyObj request)
        {
            await iEmployeeTrService.AddEditEmployeeAndFamily(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj request)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeCode(request);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetEmployeeByEmployeeId(ReqByIdObj request)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeId(request);

            return new JsonResult(res);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllEmployee()
        {
            ResAllEmployeeObj res = iEmployeeTrObService.GetAllEmployee().Result;

            return new JsonResult(res);
        }
    }
}
