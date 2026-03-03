using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Request.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.Room;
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

        public RoomController(
            IRoomTrObService iRoomTrObService,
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
        public async Task<JsonResult> AddRoom(ReqAddRoomObj Req)
        {
            var result = await iRoomTrService.AddRoom(Req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditRoom(ReqEditRoomObj Req)
        {
            var result = await iRoomTrService.EditRoom(Req);
            return new JsonResult(result);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqDeleteRoomObj Req)
        {
            await iRoomTrService.DeleteRoom(Req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}