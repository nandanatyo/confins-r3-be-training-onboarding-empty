using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Req.Generic;
using AdIns.Template.DTO.Req.Office;
using AdIns.Template.DTO.Res.Employee;
using AdIns.Template.DTO.Res.Office;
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
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService iOfficeTrObService;
        private readonly IOfficeTrService iOfficeTrService;
        public OfficeController(IOfficeTrObService iOfficeTrObService, IOfficeTrService iOfficeTrService)
        {
            this.iOfficeTrObService = iOfficeTrObService;
            this.iOfficeTrService = iOfficeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListEmployeeByOfficeId(ReqByIdObj req)
        {
            ResListEmployeeByOfficeObj response = iOfficeTrObService.GetListEmployeeByOfficeId(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllChildOffices(ReqByIdObj req)
        {
            ResListOfficeObj response = iOfficeTrObService.GetAllChildOffices(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllParentOffices()
        {
            ResListOfficeObj response = iOfficeTrObService.GetAllParentOffices().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req)
        {
            ResOfficeObj response = iOfficeTrService.AddOfficeAndEmployees(req).Result;



            return new JsonResult(response);
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditOfficeAndEmployees(ReqEditOfficeAndEmployeesObj req)
        {
            ResOfficeObj response = iOfficeTrService.EditOfficeAndEmployees(req).Result;



            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeByOfficeId(ReqByIdObj req)
        {
            ResOfficeAndEmployeesObj response = iOfficeTrObService.GetOfficeByOfficeId(req).Result;

            return new JsonResult(response);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> EditOfficeAndEmployees(ReqAddOfficeAndEmployeesObj req)
        //{
        //    Office response = iOfficeTrService.AddOfficeAndEmployees(req).Result;

        //    return new JsonResult(response);
        //}
    }
}
