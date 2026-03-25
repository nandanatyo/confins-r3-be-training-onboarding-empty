using AdIns.Core.Filter;
using AdIns.Template.DTO.Response.Family;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FamilyController : Controller
    {
        private readonly IFamilyTrObService iFamilyTrObService;

        public FamilyController(IFamilyTrObService iFamilyTrObService)
        {
            this.iFamilyTrObService = iFamilyTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListFamilyRelations()
        {
            List<ResRefFamilyRelationObj> familyRelations = await iFamilyTrObService.GetAllFamilyRelations();
            return new JsonResult(familyRelations);
        }
    }
}
