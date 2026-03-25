using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.request.general;
using AdIns.Template.DTO.request.office;
using AdIns.Template.DTO.response.employee;
using AdIns.Template.DTO.response.general;
using AdIns.Template.DTO.response.office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService officetrObService;
        private readonly IOfficeTrService officetrService;

        public OfficeController(IOfficeTrObService officetrObService, IOfficeTrService officetrService)
        {
            this.officetrObService = officetrObService;
            this.officetrService = officetrService;
        }


        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetEmployeeByOfficeCode(ReqByCodeObj req)
        {
            ResEmployeeByOfficeListObj res = await officetrObService.GetEmployeeByOfficeCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetChildOfficeByParentCode(ReqByCodeObj req)
        {
            ResOfficeListObj res = await officetrObService.GetChildOfficeByParentCode(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllParentOffice()
        {
            ResOfficeListObj res = await officetrObService.GetAllParentOffice();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeDataByOfficeCode(ReqByCodeObj req)
        {
            ResOfficeDetailObj res = await officetrObService.GetOfficeDetail(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOffice(ReqAddEditOfficeObj req)
        {
            await officetrService.AddEditOffice(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}