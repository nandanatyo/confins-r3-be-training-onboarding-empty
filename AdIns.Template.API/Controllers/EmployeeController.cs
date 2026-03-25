using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Res.Employee;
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
    public class EmployeeController : Controller
    {
        private IEmployeeTrObService iEmployeeTrObService { get; }
        private IEmployeeTrService iEmployeeTrService { get; }

        public EmployeeController(IEmployeeTrObService iEmployeeTrObService, IEmployeeTrService iEmployeeTrService)
        {
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
        }


        [Route("GetEmployeeByEmployeeCode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeCode(req);
            return new JsonResult(res);
        }

        [Route("GetAllEmployees")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployees()
        {
            ResListEmployeeObj res = await iEmployeeTrObService.GetAllEmployees();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEmployeeAndEmployeeFamily(ReqAddEmployeeAndListEmployeeFamilyObj req)
        {
            await iEmployeeTrService.AddEmployeeAndEmployeeFamily(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditEmployeeAndEmployeeFamily(ReqEditEmployeeAndListEmployeeFamilyObj req)
        {
            await iEmployeeTrService.EditEmployeeAndEmployeeFamily(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
