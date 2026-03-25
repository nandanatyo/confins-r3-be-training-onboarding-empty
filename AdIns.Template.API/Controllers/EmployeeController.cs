using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Template.DTO.request.employee;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.general;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeTrService trService;
        private readonly IEmployeeTrObService trObService;

        public EmployeeController(
            IEmployeeTrService trService,
            IEmployeeTrObService trObService)
        {
            this.trService = trService;
            this.trObService = trObService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditEmployee(ReqAddEditEmployeeObj req)
        {
            await trService.AddEditEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }

   
        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllEmployee()
        {
            ResEmployeeListObj res = await trObService.GetAll();
            return new JsonResult(res);
        }

      
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetByEmployeeCode(ReqByCodeObj req)
        {
            ResEmployeeObj res = await trObService.GetByEmployeeCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetByEmployeeId(ReqByIdObj req)
        {
            ResEmployeeObj res = await trObService.GetByEmployeeId(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> ResignEmployee(ReqByIdObj req)
        {
            await trService.ResignEmployee(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

