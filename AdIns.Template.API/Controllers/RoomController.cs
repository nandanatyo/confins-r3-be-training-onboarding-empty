using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.Generic;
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

        public async Task<JsonResult> AddRoom(ReqAddRoomObj req)
        {
            Room res = await iRoomTrService.AddRoom(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> UpdRoom(ReqUpdRoomObj req)
        {
            Room res = await iRoomTrService.UpdRoom(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DelRoom(ReqDelRoomObj req)
        {
            await iRoomTrService.DelRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRooms()
        {
            ResRoomListObj res = await iRoomTrObService.GetAllRooms();
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomTypeById(ReqByIdObj req)
        {
            ResRoomTypeObj res = await iRoomTrObService.GetRoomTypeById(req);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomByNumber(ReqByCodeObj req)
        {
            Room res = await iRoomTrObService.GetRoomByNo(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomById(ReqByIdObj req)
        {
            Room res = await iRoomTrObService.GetRoomById(req);
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllRoomTypes()
        {
            ResRoomTypeListObj res = await iRoomTrObService.GetAllRoomTypes();
            return new JsonResult(res);
        }
    }
}
