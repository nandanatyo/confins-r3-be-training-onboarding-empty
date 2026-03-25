using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.Employee;
using AdIns.Template.DTO.Request.Integration;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using System.Collections.Generic;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.DTO.Request.Office;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService _officeTrObService;
        private readonly IOfficeTrService _officeTrService;

        public OfficeController(IOfficeTrObService officeTrObService, IOfficeTrService officeTrService)
        {
            this._officeTrObService = officeTrObService;
            this._officeTrService = officeTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListBranchObjByOfficeCode(ReqByCodeObj request)
        {
            ResListBranchOfficeObj res = await _officeTrObService.GetListBranchObjByOfficeCode(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListMainBranchObj()
        {
            ResListMainOfficeObj res = await _officeTrObService.GetListMainBranchObj();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditOffice(ReqAddEditOfficeObj request)
        {
            ResOfficeObj res = await _officeTrService.AddEditOffice(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeObjByOfficeCode(ReqByCodeObj request)
        {
            ResOfficeObj res = await _officeTrObService.GetOfficeObjByOfficeCode(request);
            return new JsonResult(res);
        }
    }
}
