using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response;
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
    public class RoomController : Controller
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
        public async Task<JsonResult> AddAndEditRoom(ReqAddAndEditRoomObj req)
        {
            await iRoomTrService.AddAndEditRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByNameObj req)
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
            ResRoomListObj response = await iRoomTrObService.GetAllRooms();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomWithTypeByName(ReqByNameObj req)
        {
            ResRoomObj res = await iRoomTrObService.GetRoomWithTypeByName(req);
            return new JsonResult(res);
        }
    }
}