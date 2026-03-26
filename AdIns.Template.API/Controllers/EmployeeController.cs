using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Employee;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.Generic;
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
            this.iEmployeeTrObService = iEmployeeTrObService;
            this.iEmployeeTrService = iEmployeeTrService;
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
        public async Task<JsonResult> ResignEmployee(ReqByCodeObj req)
        {
            var response = await iEmployeeTrService.ResignEmployee(req);
            return new JsonResult(response);
        }

    }
}
