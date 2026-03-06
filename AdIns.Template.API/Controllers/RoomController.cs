using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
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
    public class RoomController : ControllerBase
    {
        private readonly IRoomTrService iRoomTrService;
        private readonly IRoomTrObService iRoomTrObService; // FIX: Use correct type and readonly

        public RoomController(
            IRoomTrService iRoomTrService,
            IRoomTrObService iRoomTrObService // FIX: Add to constructor
        )
        {
            this.iRoomTrService = iRoomTrService;
            this.iRoomTrObService = iRoomTrObService; // FIX: Assign injected dependency
        }

        // =========================
        // ADD / EDIT ROOM
        // =========================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRoom(ReqAddRoomObj req)
        {
            await iRoomTrService.AddEditRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        // =========================
        // DELETE ROOM
        // =========================
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRoom(ReqDeleteRoomObj req)
        {
            await iRoomTrService.DeleteRoom(req.Id);
            return new JsonResult(new ResponseSuccessObj());
        }
        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> GetAllRooms()

        {

            ResRoomListObj response = await iRoomTrObService.GetAllRooms(); // FIX: Use await and correct type

            return new JsonResult(response);

        }

        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> GetRoomWithTypeByName(ReqByNameObj req)

        {

            ResRoomObj res = await iRoomTrObService.GetRoomWithTypeByName(req); // FIX: Use correct type

            return new JsonResult(res);

        }

    }

}
