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
        public IEmployeeTrObService iEmployeeTrObService { get; }
        public IEmployeeTrService iEmployeeTrService { get; }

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
            ResEmployeeAndOfficeAndZipCodeObj res = await iEmployeeTrObService.GetEmployeeByEmployeeCode(req);
            return new JsonResult(res);
        }

        [Route("GetAllEmployees")]
        [HttpPost]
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


    }
}
