using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.CustAddr;
using AdIns.Template.DTO.Request.general;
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
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CustController : ControllerBase
    {
        private readonly ICustTrObService iCustTrObService;
        private readonly ICustTrService iCustTrService;

        public CustController(ICustTrObService iCustTrObService,
            ICustTrService iCustTrService)
        {
            this.iCustTrObService = iCustTrObService;
            this.iCustTrService = iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult>GetAllCustDataByCustId(ReqByIdObj request)
        {
            ResCustAndCustAddrObj custData = await iCustTrObService.GetAllCustDataByCustId(request);
            return new JsonResult(custData);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            await iCustTrService.AddCustAndCustAddr(request);
            return new JsonResult(new ResponseSuccessObj());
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditCustAndCustAddr(ReqEditCustAndListCustAddrObj request)
        {
            await iCustTrService.EditCustAndCustAddr(request);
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
