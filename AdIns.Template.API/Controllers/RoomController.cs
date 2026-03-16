using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.General;
using AdIns.Template.DTO.Response.Room;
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
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTrService iRoomTrService;
        public RoomController(IRoomTrObService iRoomTrObService,
            IRoomTrService iRoomTrService)
        {
            this.iRoomTrService = iRoomTrService;
            this.iRoomTrObService = iRoomTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoom(ReqAddRoomObj request)
        {
            ResRoomObj room = await iRoomTrService.AddRoom(request);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByIdObj request)
        {
            await iRoomTrService.DeleteRoom(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoomByRoomNumber(ReqByNumberObj request)
        {
            await iRoomTrService.DeleteRoomByRoomNumber(request);
            return new JsonResult(new ResSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditRoom(ReqEditRoomObj request)
        {
            ResRoomObj room = await iRoomTrService.EditRoom(request);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRooms()
        {
            ResListRoomObj room = await iRoomTrObService.GetAllRoom();
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllAvailableRooms()
        {
            ResListRoomObj room = await iRoomTrObService.GetAllAvailableRooms();
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomId(ReqByIdObj request)
        {
            ResRoomRoomTypeObj room = await iRoomTrObService.GetRoomDisplayByRoomId(request);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomNumber(ReqByNumberObj request)
        {
            ResRoomRoomTypeObj room = await iRoomTrObService.GetRoomDisplayByRoomNumber(request);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllAvailableConnectedRoom()
        {
            ResListRoomObj room = await iRoomTrObService.GetAllAvailableConnectedRoom();
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCurrentConnectedRoom(ReqByIdOptionalObj request)
        {
            ResListRoomObj room = await iRoomTrObService.GetCurrentConnectedRoom(request);
            return new JsonResult(room);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByConnectedRoomId(ReqByIdObj request)
        {
            ResRoomRoomTypeObj room = await iRoomTrObService.GetRoomByConnectedRoomId(request);
            return new JsonResult(room);
        }
    }
}
