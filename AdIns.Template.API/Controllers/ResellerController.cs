using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Reseller;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ResellerController : ControllerBase
    {
        public readonly IResellerTrObService iResellerTrObService;
        public readonly IResellerTrService iResellerTrService;

        public ResellerController(IResellerTrObService iResellerTrObService, IResellerTrService iResellerTrService)
        {
            this.iResellerTrObService = iResellerTrObService;
            this.iResellerTrService = iResellerTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetResellerByCustId(ReqByIdObj req)
        {
            Reseller response = iResellerTrObService.GetResellerByCustId(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddReseller(ReqAddResellerObj req)
        {
            await iResellerTrService.AddReseller(req);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
