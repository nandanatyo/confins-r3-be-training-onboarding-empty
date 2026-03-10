using AdIns.Core.Filter;
using AdIns.DataModel.Generic;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Request.ref_addr;
using AdIns.Template.DTO.Response;
using AdIns.Template.Interface.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using ResponseSuccessObj = AdIns.Template.DTO.Response.ResponseSuccessObj;

namespace AdIns.Template.WebAPI.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddrController : Controller
    {
        private readonly IRefAddrService iRefAddrService;

        public RefAddrController(IRefAddrService iRefAddrService)
        {
            this.iRefAddrService = iRefAddrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefAddr(ReqAddRefAddr req)
        {
            await iRefAddrService.AddEditAsync(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefAddrService.GetListKeyValueRefAddressKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
        }

    }
}