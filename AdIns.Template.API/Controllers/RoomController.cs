using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiversion}/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrService iRoomTrService;
        public RoomController (IRoomTrService iRoomTrService)
        {
           this.iRoomTrService = iRoomTrService; 
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddRoom(ReqAddEditRoomObj request)
        {
            await iRoomTrService.AddRoom(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> EditRoom(ReqAddEditRoomObj request)
        {
            await iRoomTrService.EditRoom(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteRoom(ReqAddEditRoomObj request)
        {
            await iRoomTrService.DeleteRoom(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
