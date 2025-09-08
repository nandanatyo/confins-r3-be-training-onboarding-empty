using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.OrderD;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefDocumentController : ControllerBase
    {
        public readonly IRefDocumentTrObService iRefDocumentTrObService;

        public RefDocumentController(IRefDocumentTrObService iRefDocumentTrObService)
        {
            this.iRefDocumentTrObService = iRefDocumentTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefDocumentByRefDocumentId(ReqByIdObj req)
        {
            RefDocument response = iRefDocumentTrObService.GetRefDocumentByRefDocumentId(req).Result;

            return new JsonResult(response);
        }
    }
}
