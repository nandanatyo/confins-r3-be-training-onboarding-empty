using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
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
            ResRoomTypeListObj res = await iRoomTypeTrObService.GetAllRoomTypes();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomTypeByRoomTypeId(ReqByIdObj request)
        {
           ResRoomTypeObj res = await iRoomTypeTrObService.GetRoomTypeById(request);
           return new JsonResult(res);
        }
    }
}
