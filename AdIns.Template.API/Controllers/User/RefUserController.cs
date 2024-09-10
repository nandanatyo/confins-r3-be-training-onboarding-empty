using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.RefUser;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.User;

[ApiVersion("1")]
[Route("v{X-Version:apiVersion}/[controller]")]
[ApiController]
[Authorize]
public class RefUserController : ControllerBase
{
    private readonly IRefUserService iRefUserService;
    public RefUserController(IRefUserService iRefUserService)
    {
        this.iRefUserService = iRefUserService;
    }

    [Route("AddRefUser")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> AddUser(ReqAddUserObj request)
    {
        ResponseSuccessObj response = iRefUserService.AddUser(request).Result;
        return new JsonResult(response);
    }

    [Route("DeleteRefUser")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> DeleteUser(ReqDeleteUserObj request)
    {
        ResponseSuccessObj response = iRefUserService.DeleteUser(request).Result;
        return new JsonResult(response);
    }

    [Route("UpdateRefUser")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> UpdateUser(ReqUpdateUserObj request)
    {
        ResponseSuccessObj response = iRefUserService.UpdateUser(request).Result;
        return new JsonResult(response);
    }

}
