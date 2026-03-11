using AdIns.Core.Filter;
using AdIns.Journal.DataModel.Generic;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.room;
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
    public class RoomController : Controller
    {
        private readonly IRoomTrObService iRoomTrObService;
        private readonly IRoomTrService iRoomTrService;

        public RoomController(
            IRoomTrObService iRoomTrObService,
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
        public async Task<JsonResult> Add(ReqAddRoomObj req)
        {
            await iRoomTrService.AddRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Edit(ReqEditRoomObj req)
        {
            await iRoomTrService.UpdateRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> Delete(ReqByIdObj req)
        {
            await iRoomTrService.DeleteRoom(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRooms()
        {
            var rooms = await iRoomTrObService.GetAllRoomsWithTypeName();

            return new JsonResult(new
            {
                ListRoomObj = rooms
            });
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomByRoomNumber(GetByCodeObj req)
        {
            var room = await iRoomTrObService.GetRoomByRoomNumber(req.code);

            return new JsonResult(new
            {
                RoomByRoomNumber = room,
            });
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListRoomType()
        {

            var listRoomType = await iRoomTrObService.GetListRoomType();
            var response = new
            {
                ListRoomType = listRoomType
            };

            return new JsonResult(response);
        }
    }
}