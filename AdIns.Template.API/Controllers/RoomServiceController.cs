using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.BusinessService.TransactionObjectService;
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

        public async Task<JsonResult> GetRoomServiceByResId(ReqByNoObj request)
        {
            var res = await iRoomServiceTrObService.GetRoomServiceByResId(request);
            return new JsonResult(res);
        }
    }
}
