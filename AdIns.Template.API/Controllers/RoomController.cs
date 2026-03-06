using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.room;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.room;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]

    public class RoomController : ControllerBase
    {
        public readonly IRoomTrService iRoomTrService;
        public readonly IRoomTrObService iRoomTrObService;

        public RoomController(IRoomTrService iRoomTrService, IRoomTrObService iRoomTrObService)
        {
            this.iRoomTrService = iRoomTrService;
            this.iRoomTrObService = iRoomTrObService;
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
        public async Task<JsonResult> GetAllRooms()
        {
            ResListRoomObj response = await iRoomTrObService.GetAllRooms();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomNumber(ReqByNumberObj req)
        {
            Room room = await iRoomTrObService.GetRoomByRoomNumber(req);

            if(room == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
            }
            ResRoomObj res = new ResRoomObj()
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomStat = room.RoomStat,
                RoomTypeId = room.RoomTypeId,
                MaxCapacity = room.MaxCapacity,
                PricePerNight = room.PricePerNight,
                ConnectedRoomId = room.ConnectedRoomId
            };
            return new JsonResult(res);
        }
    }
}
