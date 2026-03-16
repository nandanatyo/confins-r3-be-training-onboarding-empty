using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.RoomService;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomServiceController : ControllerBase
    {
        private readonly IRoomServiceTrObService iRoomServiceTrObService;

        public RoomServiceController(IRoomServiceTrObService iRoomServiceTrObService)
        {
            this.iRoomServiceTrObService = iRoomServiceTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRoomServicesByReservationId(ReqByIdObj request)
        {
            ResListRoomServiceObj res = await iRoomServiceTrObService.GetRoomServicesByReservationId(request);
            return new JsonResult(res);
        }
    }
}
