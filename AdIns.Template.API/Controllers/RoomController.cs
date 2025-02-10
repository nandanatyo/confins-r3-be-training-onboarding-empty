using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Cust;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Reservation;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Room;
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
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTrService iRoomTrService;

        public RoomController(IRoomTrObService iRoomTrObService, IRoomTrService iRoomTrService)
        {
            this.iRoomTrObService = iRoomTrObService;
            this.iRoomTrService = iRoomTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomId(ReqByIdObj req)
        {
            Room room = iRoomTrObService.GetRoomByRoomId(req).Result;

            ResRoomObj res = new ResRoomObj()
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomTypeId = room.RoomTypeId,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                RoomStat = room.RoomStat,
                ConnectedRoomId = room.ConnectedRoomId,
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomNumber(ReqByCodeObj req)
        {
            Room room = iRoomTrObService.GetRoomByRoomNumber(req).Result;

            ResRoomObj res = new ResRoomObj()
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                RoomTypeId = room.RoomTypeId,
                PricePerNight = room.PricePerNight,
                MaxCapacity = room.MaxCapacity,
                RoomStat = room.RoomStat,
                ConnectedRoomId = room.ConnectedRoomId,
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddNewRoom(ReqAddRoomObj request)
        {
            await iRoomTrService.AddNewRoom(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckOutRoom(ReqByReservationIdObj request)
        {
            await iRoomTrService.CheckOutRoom(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost, HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomAndRoomType()
        {
            ResListRoomAndRoomTypeObj response = iRoomTrObService.GetRoomAndRoomType().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByIdObj request)
        {
            await iRoomTrService.DeleteRoom(request);

            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoomAndRoomType(ReqAddRoomAndRoomTypeObj request)
        {
            await iRoomTrService.AddRoomAndRoomType(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditRoomAndRoomType(ReqAddRoomAndRoomTypeObj request)
        { 
            await iRoomTrService.EditRoomAndRoomType(request);

            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomAndRoomTypeById(ReqByIdObj req)
        {
            ResListRoomAndRoomTypeObj response = iRoomTrObService.GetRoomAndRoomTypeById(req).Result;

            return new JsonResult(response);
        }
    }
}
