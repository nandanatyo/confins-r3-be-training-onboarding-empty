using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.cust;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.cust;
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
        private readonly ICustTrService iCustTrService;
        private readonly ICustTrObService iCustTrObService;

        public CustController(ICustTrService iCustTrService, ICustTrObService iCustTrObService)
        {
            this.iCustTrObService = iCustTrObService;
            this.iCustTrService = iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            await iCustTrService.AddCustAndCustAddr(req);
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByCustId(ReqByIdObj req)
        {
            ResCustAndCustAddrObj response = iCustTrObService.GetAllCustDataByCustId(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustId(ReqByIdObj req)
        {
            Cust response = iCustTrObService.GetCustByCustId(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCustAddr(ReqAddEditCustAndListCustAddrObj req)
        {
            await iCustTrService.AddEditCustAndCustAddr(req);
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

    }
}

