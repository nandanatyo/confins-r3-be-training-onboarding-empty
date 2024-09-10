using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.RefUserOfRole;
using AdIns.Template.DTO.Request.WorkingHourSchmH;
using AdIns.Template.DTO.Response.WorkingHourSchm;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.WorkingHourSchm
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class WorkingHourSchmController : ControllerBase
    {
        private readonly IWorkingHourSchmHService iWorkingHourSchmService;

        public WorkingHourSchmController(IWorkingHourSchmHService iWorkingHourSchmService)
        {
            this.iWorkingHourSchmService = iWorkingHourSchmService;
        }

        [Route("GetWorkingHourSchmHByWorkingHourSchmCode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetWorkingHourSchmHByWorkingHourSchmCode(string workingHourCode)
        {
            WorkingHourSchmH response = iWorkingHourSchmService.GetWorkingHourSchmHByWorkingHourSchmCode(workingHourCode).Result;
            return new JsonResult(response);
        }

        [Route("GetWorkingHourSchmHByWorkingHourSchmHId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetWorkingHourById(long workingHourId)
        {
            WorkingHourSchmH response = iWorkingHourSchmService.GetWorkingHourById(workingHourId).Result;
            return new JsonResult(response);
        }

        [Route("GetListActiveWorkingHourSchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListActiveWorkingHourSchmH()
        {
            ResListActiveWorkingHourSchmH response = iWorkingHourSchmService.GetListActiveWorkingHourSchmH().Result;
            return new JsonResult(response);
        }

        [Route("AddWorkingHourSchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddWorkingHourSchmH(ReqAddWorkingHourSchmHObj request)
        {
            ResponseSuccessObj response = iWorkingHourSchmService.AddWorkingHourSchmH(request).Result;
            return new JsonResult(response);
        }

        [Route("DeleteWorkingHourSchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteWorkingHourSchmH(ReqDeleteWorkingHourSchmHObj request)
        {
            ResponseSuccessObj response = iWorkingHourSchmService.DeleteWorkingHourSchmH(request).Result;
            return new JsonResult(response);
        }

        [Route("UpdateWorkingHourSchmH")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateWorkingHourSchmH(ReqUpdateWorkingHourSchmHObj request)
        {
            ResponseSuccessObj response = iWorkingHourSchmService.UpdateWorkingHourSchmH(request).Result;
            return new JsonResult(response);
        }

    }
}
