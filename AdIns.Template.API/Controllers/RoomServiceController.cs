using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DTO.Responses.RoomType;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Responses.RoomService;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class RoomServiceController : Controller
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
        public async Task<JsonResult> GetRoomServiceById(ReqByIdObj req)
        {
            RoomService service = await iRoomServiceTrObService.GetRoomServiceById(req);
            ResRoomServiceObj response = new ResRoomServiceObj()
            {
                RoomServiceId = service.ServiceId,
                ServiceDescr = service.ServiceDescr,
                ServiceDt = service.ServiceDt,
                ServicePrice = service.ServicePrice
            };
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRoomServiceByReservationId(ReqByIdObj req)
        {
            ResListRoomServiceObj response = await iRoomServiceTrObService.GetAllRoomServiceByReservationId(req);
            return new JsonResult(response);
        }
    }
}
