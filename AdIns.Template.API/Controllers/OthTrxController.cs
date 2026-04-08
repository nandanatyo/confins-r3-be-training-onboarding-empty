using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request.OthTrx;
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
    public class OthTrxController: ControllerBase
    {
        private readonly IOthTrxTrService iOthTrxTrService;
        private readonly IOthTrxTrObService iOthTrxTrObService;

        public OthTrxController(IOthTrxTrService othTrxTrService, IOthTrxTrObService othTrxTrxObService)
        {
            this.iOthTrxTrService = othTrxTrService;
            this.iOthTrxTrObService = othTrxTrxObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult>AddOthTrx(ReqAddOthTrxHObj request)
        {
            await iOthTrxTrService.AddOthTrx(request);
            return new JsonResult(new ResponseSuccessObj());
        }   

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOthTrxD(ReqAddListOthTrxDObj request)
        {
            await iOthTrxTrService.AddOthTrxD(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
