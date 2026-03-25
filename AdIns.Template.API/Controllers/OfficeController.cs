using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.Generic;
using AdIns.Template.DTO.Request.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/Office")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrService officeTrService;
        private readonly IOfficeTrObService officeTrObService;

        public OfficeController(
            IOfficeTrService officeTrService,
            IOfficeTrObService officeTrObService)
        {
            this.officeTrService = officeTrService;
            this.officeTrObService = officeTrObService;
        }

        [HttpPost]
        [Route("AddOffice")]
        public async Task<JsonResult> AddOffice(ReqAddOfficeObj req)
        {
            await officeTrService.AddOffice(req);
            return new JsonResult("Success");
        }

        [HttpPost]
        [Route("EditOffice")]
        public async Task<JsonResult> EditOffice(ReqEditOfficeObj req)
        {
            await officeTrService.EditOffice(req);
            return new JsonResult("Success");
        }

        [HttpPost]
        [Route("GetOfficeById")]
        public async Task<JsonResult> GetOfficeById(ReqGetByIdObj req)
        {
            var res = await officeTrObService.GetOfficeById(req);
            return new JsonResult(res);
        }

        [HttpPost]
        [Route("GetOfficeWithEmployeesByCode")]
        public async Task<JsonResult> GetOfficeWithEmployeesByCode(ReqGetOfficeByCodeObj req)
        {
            var res = await officeTrObService.GetOfficeWithEmployeesByCode(req);
            return new JsonResult(res);
        }

        [HttpPost]
        [Route("GetMainBranchOffices")]
        public async Task<JsonResult> GetMainBranchOffices()
        {
            var res = await officeTrObService.GetMainBranchOffices();
            return new JsonResult(res);
        }
    }
}