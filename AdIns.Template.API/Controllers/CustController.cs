using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustAddr;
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
    public class CustController : ControllerBase
    {
        private readonly ICustTrService iCustTrService;
        private readonly ICustTrObService iCustTrObService;
        public CustController(ICustTrService iCustTrService, ICustTrObService iCustTrObService)
        {
            this.iCustTrService = iCustTrService;
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustDataByCustId(ReqByIdObj request)
        {
            ResCustAndCustAddrObj res = await iCustTrObService.GetCustDataByCustId(request);
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCustAndCustAddr(ReqAddEditCustAndListCustAddrObj request)
        {
            Cust cust = await iCustTrService.AddEditCustAndCustAddr(request);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1.0")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = await iCustTrObService.GetCustAndCustAddrObj();
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            await iCustTrService.AddCustAndWishlistFanout(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
