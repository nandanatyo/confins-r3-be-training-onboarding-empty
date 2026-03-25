using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.FamilyRelation;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Google.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefFamilyRelationController : ControllerBase
    {
        private readonly IRefFamilyRelationService iRefFamilyRelationService;

        public RefFamilyRelationController(IRefFamilyRelationService refFamilyRelationService)
        {
            this.iRefFamilyRelationService = refFamilyRelationService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefFamilyRelation()
        {
            var result = await iRefFamilyRelationService.GetAll();

            return new JsonResult(new ResRefFamilyRelationListObj {
                ListRefFamilyRelation = result
            });
        }
    }
}
