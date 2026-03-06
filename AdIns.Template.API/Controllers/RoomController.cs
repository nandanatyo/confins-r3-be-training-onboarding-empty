using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Room;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrService roomTrService;
        private readonly IRoomTrObService roomTrObService;

        public RoomController(IRoomTrService roomTrService, IRoomTrObService roomTrObService)
        {
            this.roomTrService = roomTrService;
            this.roomTrObService = roomTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoom(ReqAddEditRoomObj req)
        {
            await roomTrService.AddRoom(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditRoom(ReqAddEditRoomObj req)
        {
            await roomTrService.EditRoom(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByIdObj req)
        {
            await roomTrService.DeleteRoom(req);
            return new JsonResult(new ResponseSuccesObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoom(ReqByIdObj req)
        {
            ResRoomWithTypeObj room = await roomTrObService.GetRoomById(req);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRoomsWithType()
        {
            ResListRoomWithTypeObj result = await roomTrObService.GetAllRoomsWithType();
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRoomTypes()
        {
            ResListRoomTypeObj result = await roomTrObService.GetAllRoomTypes();
            return new JsonResult(result);
        }
    }
}
