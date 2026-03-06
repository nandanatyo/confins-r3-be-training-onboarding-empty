using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Responses.Room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTrService iRoomTrService;

        public RoomController(IRoomTrObService iRoomTrObService,
            IRoomTrService iRoomTrService)
        {
            this.iRoomTrObService = iRoomTrObService;
            this.iRoomTrService = iRoomTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditRoom(ReqAddEditRoomObj req)
        {
            await iRoomTrService.AddEditRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomById(ReqByIdObj req)
        {
            Room room = await iRoomTrObService.GetRoomById(req);
            ResRoomObj response = new ResRoomObj()
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
            };
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRooms()
        {
            ResRoomListObj response =  await iRoomTrObService.GetAllRooms();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteRoom(ReqDeleteRoomObj req)
        {
            await iRoomTrService.DeleteRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomByRoomNumber(ReqByNumberObj req)
        {
            Room room = await iRoomTrObService.GetRoomByNumber(req);
            ResRoomObj response = new ResRoomObj()
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                ConnectedRoomId = room.ConnectedRoomId,
            };
            return new JsonResult(response);
        }
    }
}
