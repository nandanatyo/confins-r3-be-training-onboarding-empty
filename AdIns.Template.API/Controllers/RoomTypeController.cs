using AdIns.Template.DTO.Response.RoomType;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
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
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllRoomType()
        {
            var roomTypes = await iRoomTypeTrObService.GetAllRoomType();

            return Ok(new ResRoomTypeListObj
            {
                RoomTypes = roomTypes
            });
        }
    }
}