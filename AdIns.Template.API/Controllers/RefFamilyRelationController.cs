using AdIns.Core.Filter;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class RefFamilyRelationController : ControllerBase
    {
        private readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;

        public RefFamilyRelationController(
             IRefFamilyRelationTrObService iRefFamilyRelationTrObService)
        {
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllFamilyRelation()
        {
            var response = await iRefFamilyRelationTrObService.GetAllFamilyRelation();
            return new JsonResult(response);
        }
    }
}
