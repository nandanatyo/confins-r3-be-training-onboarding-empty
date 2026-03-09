using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Response.RefIdentityType;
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

        public async Task<JsonResult> GetAllRefIdentityTypes()
        {
            ResIdentityTypeListObj res = await iRefIdentityTypeTrObService.GetAllRefIdentityTypes();
            return new JsonResult(res);
        }
    }
}
