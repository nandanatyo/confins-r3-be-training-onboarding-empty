using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.DTO.response.family;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class FamilyController : ControllerBase
    {
        private readonly IFamilyTrObService familytrObService;

        public FamilyController(IFamilyTrObService familytrObService)
        {
            this.familytrObService = familytrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefFamilyRelation()
        {
            ResRefFamilyRelationListObj res = await familytrObService.GetAllRefFamilyRelation();
            return new JsonResult(res);
        }
    }
}