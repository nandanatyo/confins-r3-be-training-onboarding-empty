using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Room;
using AdIns.Template.DTO.Response.generic;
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
            this.iRoomTrService = iRoomTrService;
            this.iRoomTrObService = iRoomTrObService;
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]//s
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRoom (ReqAddEditRoomObj req)
        {
            await iRoomTrService.AddEditRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]//s
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqByCodeObj req)
        {
            await iRoomTrService.DeleteRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

    }
}
