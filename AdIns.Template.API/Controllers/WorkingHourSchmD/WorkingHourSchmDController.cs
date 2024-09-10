using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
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
    public class WorkingHourSchmDController : ControllerBase
    {
        private readonly IWorkingHourSchmDService iWorkingHourSchmDService;

        public WorkingHourSchmDController(IWorkingHourSchmDService iWorkingHourSchmService)
        {
            this.iWorkingHourSchmDService = iWorkingHourSchmService;
        }

        [Route("GetWorkingHourSchmDByWorkingHourSchmHId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetWorkingHourSchmDByWorkingHourSchmHId(long WorkingHourSchmHId)
        {
            WorkingHourSchmD response = iWorkingHourSchmDService.GetWorkingHourSchmDByWorkingHourSchmHId(WorkingHourSchmHId).Result;
            return new JsonResult(response);
        }
        [Route("GetListWorkingHourSchmDByWorkingHourSchmHId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListWorkingHourSchmDByWorkingHourSchmHId(long WorkingHourSchmHId)
        {
            ResListWorkingHourSchmD response = iWorkingHourSchmDService.GetListWorkingHourSchmDByWorkingHourSchmHId(WorkingHourSchmHId).Result;
            return new JsonResult(response);
        }
    }
}
