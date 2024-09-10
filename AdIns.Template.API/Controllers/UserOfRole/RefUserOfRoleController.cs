using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService;
using AdIns.Template.DTO.Request.RefUser;
using AdIns.Template.DTO.Request.RefUserOfRole;
using AdIns.Template.DTO.Response.RefUserOfRole;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.UserOfRole
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class RefUserOfRoleController : ControllerBase
    {
        private readonly IRefUserOfRoleService iRefUserOfRoleService;
        public RefUserOfRoleController(IRefUserOfRoleService iRefUserOfRoleService)
        {
            this.iRefUserOfRoleService = iRefUserOfRoleService;
        }

        [Route("AddRefUser")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddUserOfRole(ReqAddUserOfRole request)
        {
            ResponseSuccessObj response = iRefUserOfRoleService.AddUserOfRole(request).Result;
            return new JsonResult(response);
        }

        [Route("GetListUserOfRole")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListUserOfRole(ReqListUserOfRoleObj request)
        {
            ResListRefUserOfRoleObj response = iRefUserOfRoleService.GetListRefUserOfRole(request).Result;
            return new JsonResult(response);
        }
    }
}
