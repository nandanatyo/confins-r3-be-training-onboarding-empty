using System;
using AdIns.Core.Filter;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.General;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrService iRoomTrService;

        public RoomController(IRoomTrService _iRoomTrService)
        {
            this.iRoomTrService = _iRoomTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoom(ReqAddRoomObj request)
        {
            await iRoomTrService.AddRoom(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateStatRoom(ReqUpdateStatRoomObj request)
        {
            await iRoomTrService.UpdateStatRoom(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqDeleteRoomObj request)
        {
            await iRoomTrService.DeleteRoom(request);
            return new JsonResult(new ResSuccessObj());
        }
    }
}

