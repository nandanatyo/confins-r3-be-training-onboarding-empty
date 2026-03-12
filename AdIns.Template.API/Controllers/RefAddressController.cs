using AdIns.Core.Filter;
using AdIns.DataModel.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.RefAddress;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddressController : ControllerBase
    {
        private readonly IRefAddressTrObService iRefAddressTrObService;
        private readonly IRefAddressTrService iRefAddressTrService;

        public RefAddressController(IRefAddressTrObService iRefAddressTrObService,
            IRefAddressTrService iRefAddressTrService)
        {
            this.iRefAddressTrObService = iRefAddressTrObService;
            this.iRefAddressTrService = iRefAddressTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddRefAddress(ReqAddRefAddressObj req)
        {
            await iRefAddressTrService.AddRefAddress(req);
            return new JsonResult(new DTO.Response.Generic.ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefAddressTrObService.GetListKeyValueRefAddressKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
        }
    }
}
