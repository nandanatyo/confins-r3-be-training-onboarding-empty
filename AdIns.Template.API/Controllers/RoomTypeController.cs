using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.RoomType;
using AdIns.Template.DTO.Response.RoomType;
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
    [Authorize]
    public class RoomTypeController : ControllerBase
    {
    
        private readonly IRoomTypeTrObService iRoomTypeTrObService;
        private readonly IRoomTypeTrService iRoomTypeTrService;

        public RoomTypeController(IRoomTypeTrService iRoomTypeTrService, IRoomTypeTrObService iRoomTypeTrObService)
        {
            this.iRoomTypeTrService = iRoomTypeTrService;
            this.iRoomTypeTrObService = iRoomTypeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRoomType(ReqRoomTypeObj request)
        {
            await this.iRoomTypeTrService.AddRoomType(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRoomTypes()
        {
            ResListRoomTypeObj response = iRoomTypeTrObService.GetAllRoomTypes().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddTestingRoomType(ReqRoomTypeObj request)
        {
            await this.iRoomTypeTrService.AddTestingRoomType(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
