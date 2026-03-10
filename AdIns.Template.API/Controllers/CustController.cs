using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Generic;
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
    public class CustController : Controller
    {
        private readonly ICustTrObService iCustTrObService;
        private readonly ICustTrService iCustTrService;
        //private readonly ICustTrService iCustTrService;

        public CustController(
            ICustTrObService iCustTrObService, ICustTrService iCustTrService
             )
        {
            this.iCustTrObService = iCustTrObService;
            this.iCustTrService = iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var res = await iCustTrObService.GetAllCustDataByCustId(req);

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            await iCustTrService.AddEditCustAndCustAddr(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = iCustTrObService.GetCustAndCustAddrData().Result;
            return new JsonResult(res);
        }

    }
}
