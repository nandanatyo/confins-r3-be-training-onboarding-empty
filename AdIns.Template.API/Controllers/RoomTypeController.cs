using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Room;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Responses.RoomType;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomTypeController : ControllerBase
    {
        private readonly IRoomTypeTrObService iRoomTypeTrObService;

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
            ResRoomTypeListObj response =  await iRoomTypeTrObService
                .GetAllRoomTypes();
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetRoomTypeByRoomTypeId(ReqByIdObj req)
        {
            RoomType roomType = await iRoomTypeTrObService
                .GetRoomTypeById(req);

            ResRoomTypeObj response = new ResRoomTypeObj()
            {
                RoomTypeCode = roomType.RoomTypeCode,
                RoomTypeId = roomType.RoomTypeId,
                RoomTypeName = roomType.RoomTypeName,
                IsActive = roomType.IsActive
            };

            return new JsonResult(response);
        }
    }
}
