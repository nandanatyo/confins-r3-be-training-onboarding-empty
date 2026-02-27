using AdIns.Core.Filter;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.General;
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
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObServices;
        private readonly IRefAddrTrService iRefAddrTrServices;

        public RefAddrController(IRefAddrTrObService iRefAddrTrObService, IRefAddrTrService iRefAddrTrService)
        {
            this.iRefAddrTrObServices = iRefAddrTrObService;
            this.iRefAddrTrServices = iRefAddrTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await iRefAddrTrServices.AddRefAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
