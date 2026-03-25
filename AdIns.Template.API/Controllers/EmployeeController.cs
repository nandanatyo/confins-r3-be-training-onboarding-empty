using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.FamilyRelation;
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
        private readonly IEmployeeTrObService iEmployeeTrObService;
        private readonly IEmployeeTrService iEmployeeTrService;

        public EmployeeController(IEmployeeTrService employeeTrService, IEmployeeTrObService employeeTrObService)
        {
            this.iEmployeeTrObService = employeeTrObService;
            this.iEmployeeTrService = employeeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj request)
        {
            await iEmployeeTrService.AddEditEmployee(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByIdObj request)
        {
            await iEmployeeTrService.ResignEmployee(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeDataById(ReqByIdObj request)
        {
            var res = await iEmployeeTrObService.GetEmployeeDataById(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAssignEmployeeList()
        {
            var result = await iEmployeeTrObService.GetAssignEmployeeList();

            return new JsonResult(new ResEmployeeOfficeListObj
            {
                ListEmployee = result
            });
        }
    }
}
