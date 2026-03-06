using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.room;
using AdIns.Template.DTO.Response.roomtype;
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
    public class RoomTypeController : ControllerBase
    {
        public readonly IRoomTypeTrObService iRoomTypeTrObService;

        public RoomTypeController(IRoomTypeTrObService iRoomTypeTrObService)
        {
            this.iRoomTypeTrObService = iRoomTypeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRoomTypes()
        {
            ResListRoomTypeObj response = await iRoomTypeTrObService.GetAllRoomTypes();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomTypeByRoomTypeId(ReqByIdObj req)
        {
            RoomType roomType = await iRoomTypeTrObService.GetRoomTypeByRoomTypeId(req);

            ResRoomTypeObj res = new ResRoomTypeObj()
            {
                RoomTypeId = roomType.RoomTypeId,
                RoomTypeCode = roomType.RoomTypeCode,
                RoomTypeName = roomType.RoomTypeName,
                IsActive = roomType.IsActive
            };
            return new JsonResult(res);
        }
    }
}
