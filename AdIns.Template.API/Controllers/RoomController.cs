using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrService iRoomTrService;
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomServiceTrObService iRoomServiceTrObService;
        public RoomController(IRoomTrService iRoomTrService, IRoomTrObService iRoomTrObService, IRoomServiceTrObService iRoomServiceTrObService)
        {
            this.iRoomTrObService = iRoomTrObService;
            this.iRoomTrService = iRoomTrService;
            this.iRoomServiceTrObService = iRoomServiceTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoom(ReqAddRoomObj request)
        {
            Room res = await iRoomTrService.AddRoom(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> EditRoom(ReqEditRoomObj request)
        {
            await iRoomTrService.EditRoom(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByIdObj request)
        {
            await iRoomTrService.DeleteRoom(request);
            return new JsonResult(new ResSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationId(ReqByIdObj request)
        {
            ResListRoomServiceObj res = await iRoomServiceTrObService.GetRoomServicesByReservationId(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllAvailableRooms(ReqByNumberObj request)
        {
            ResListRoomObj res = await iRoomTrObService.GetAllAvailableRooms(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRooms()
        {
            ResListRoomObj res = await iRoomTrObService.GetAllRooms();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomDetail(ReqByNumberObj request)
        {
            ResRoomDetailObj res = await iRoomTrObService.GetRoomDetail(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomNumber(ReqByNumberObj request)
        {
            ResRoomWithTypeIdObj res = await iRoomTrObService.GetRoomByRoomNumber(request);
            return new JsonResult(res);
        }
    }
}
