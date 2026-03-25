using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.FamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefFamilyRelationController : ControllerBase
    {
        private readonly IRefFamilyRelationTrObService service;

        public RefFamilyRelationController(IRefFamilyRelationTrObService service)
        {
            this.service = service;
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllFamilyRelations()
        {
            ResFamilyRelationListObj res = await service.GetAllFamilyRelation();
            return new JsonResult(res);
        }
    }
}