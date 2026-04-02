using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefMaster;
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
    public class RefMasterController: ControllerBase
    {
        private readonly IRefMasterTrObService iRefMasterTrObService;

        public RefMasterController(IRefMasterTrObService refMasterTrObService)
        {
            this.iRefMasterTrObService = refMasterTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefOffice()
        {
            ResListRefMasterObj res = await iRefMasterTrObService.GetAllRefMasterObj();
            return new JsonResult(res);
        }
    }
}
