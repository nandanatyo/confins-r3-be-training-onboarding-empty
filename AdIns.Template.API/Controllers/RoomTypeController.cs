using AdIns.Core.Filter;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomTypeController : Controller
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

        public async Task<JsonResult> GetAllRoomType()
        {
            var res = await iRoomTypeTrObService.GetAllRoomType();
            return new JsonResult(res);
        }

    }
}
