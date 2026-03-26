using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Employee;
using AdIns.Template.DTO.Response.Office;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeTrObService iOfficeTrObService;

        public OfficeController(IOfficeTrObService iOfficeTrObService)
        {
            this.iOfficeTrObService = iOfficeTrObService;
        }


        // GET OFFICE BY OFFICE ID
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOfficeMemberByParentOfficeId(ReqByIdObj req)
        {
            Office officeMember = await iOfficeTrObService.GetOfficeMemberByParentOfficeId(req);

            if (officeMember == null)
            {
                throw new Exception("Office member data not found");
            }

            ResOfficeObj res = new ResOfficeObj()
            {
                OfficeId = officeMember.OfficeId,
                OfficeCode = officeMember.OfficeCode,
                OfficeName = officeMember.OfficeName,
                MainBranch = officeMember.MainBranch,
                OfficeParentId = officeMember.OfficeParentId ?? 0,
                IsActive = officeMember.IsActive,
                OfficeAddress = officeMember.OfficeAddress,
                OfficePhoneNumber = officeMember.OfficePhoneNumber,
                RefZipcodeId = officeMember.RefZipcodeId
            };
            return new JsonResult(res);
        }
    }
}
