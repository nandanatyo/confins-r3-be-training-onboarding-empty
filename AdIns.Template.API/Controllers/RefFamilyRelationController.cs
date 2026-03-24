using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefFamilyRelationController : Controller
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

        public async Task<JsonResult> GetAllRefFamilyRelation()
        {
            ResAllRefFamilyRelationObj res = await iRefFamilyRelationTrObService.GetAllRefFamilyRelation();
            return new JsonResult(res);
        }
    }
}
