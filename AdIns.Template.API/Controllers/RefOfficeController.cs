using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefOffice;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefOfficeController: ControllerBase
    {
        private readonly IRefOfficeTrObService iRefOfficeTrObService;

        public RefOfficeController(IRefOfficeTrObService refOfficeTrObService)
        {
            this.iRefOfficeTrObService = refOfficeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefOffice()
        {
            ResListRefOfficeObj res = await iRefOfficeTrObService.GetAllRefOfficeObj();
            return new JsonResult(res);
        }
    }
}
