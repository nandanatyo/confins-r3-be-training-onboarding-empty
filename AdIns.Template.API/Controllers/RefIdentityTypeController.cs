using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.identity_type;
using AdIns.Template.DTO.Response.ref_addr;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefIdentityTypeController : ControllerBase
    {
        private readonly IRefIdentityTypeTrObService iRefIdentityTypeTrObService;

        public RefIdentityTypeController(IRefIdentityTypeTrObService iRefIdentityTypeTrObService)
        {
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefIdentityType()
        {
            ResListRefIdentityTypeObj response = iRefIdentityTypeTrObService.GetRefIdentityType().Result;

            return new JsonResult(response);
        }
    }
}