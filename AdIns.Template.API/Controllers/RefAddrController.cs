using AdIns.Core.Filter;
using AdIns.DataModel.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.refaddr;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiversion}/[controller]")]
    [ApiController]
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObService;
        private readonly IRefAddrTrService iRefAddrTrService;

        public RefAddrController(IRefAddrTrObService iRefAddrTrObService, IRefAddrTrService iRefAddrTrService)
        {
            this.iRefAddrTrObService = iRefAddrTrObService;
            this.iRefAddrTrService = iRefAddrTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj req)
        {
            await iRefAddrTrService.AddRefAddr(req);
            return new JsonResult(new DTO.Response.Generic.ResponseSuccessObj());
        }

        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefAddrTrObService.GetListKeyValueRefAddressKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
        }
    }
}
