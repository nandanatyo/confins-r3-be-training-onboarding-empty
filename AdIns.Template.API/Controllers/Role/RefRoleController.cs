using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.UserOrganization.RefRole;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.RefRole;
using AdIns.Template.DTO.Request.RefUser;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Role
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class RefRoleController : ControllerBase
    {
        private readonly IRefRoleService iRefRoleService;
        public RefRoleController(IRefRoleService iRefRoleService)
        {
            this.iRefRoleService = iRefRoleService;
        }

        [Route("AddRefRole")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRole(ReqAddRoleObj request)
        {
            ResponseSuccessObj response = iRefRoleService.AddRole(request).Result;
            return new JsonResult(response);
        }

        [Route("DeleteRefRole")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteUser(ReqDeleteRoleObj request)
        {
            ResponseSuccessObj response = iRefRoleService.DeleteRole(request).Result;
            return new JsonResult(response);
        }

        [Route("UpdateRefRole")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateRole(ReqUpdateRoleObj request)
        {
            ResponseSuccessObj response = iRefRoleService.UpdateRole(request).Result;
            return new JsonResult(response);
        }
    }
}
