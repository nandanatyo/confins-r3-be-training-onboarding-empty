using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.DTO.Response.reservation;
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
        public async Task<JsonResult> GetRoomServiceByReservationId(ReqByIdObj req)
        {
            ResListRoomServiceObj res = await iRoomServiceTrObService.GetRoomServiceByReservationId(req);
            return new JsonResult(res);
        }
    }
}
