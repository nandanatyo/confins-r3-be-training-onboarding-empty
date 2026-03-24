using AdIns.Core.Filter;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public async Task<IActionResult> GetFamilyRelations()
        {
            var result = await iFamilyTrObService.GetListFamilyRelation();
            return Ok(result);
           
        }
    }
}
