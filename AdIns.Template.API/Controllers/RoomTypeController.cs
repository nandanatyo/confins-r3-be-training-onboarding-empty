using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.General;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Response;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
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
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllActiveRoomTypes()
        {
            ResListRoomTypeObj res = await iRoomTypeTrObService.GetAllActiveRoomTypes();
            return new JsonResult(res);
        }
    }
}
