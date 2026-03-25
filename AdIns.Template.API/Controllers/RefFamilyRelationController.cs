using AdIns.Core.Filter;
using AdIns.Core.GenericApi.Dto;
using AdIns.DataModel.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefFamilyRelationController : ControllerBase
    {
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;

        public RefFamilyRelationController(IRefFamilyRelationTrObService iRefFamilyRelationTrObService)
        {
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefFamilyRelationKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefFamilyRelationTrObService.GetListKeyValueRefFamilyRelationKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
        }
    }
}
