using AdIns.Core.Filter;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.General;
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

        public CustController(ICustTrObService iCustTrObService, ICustTrService iCustTrService)
        {
            this.iCustTrObService = iCustTrObService;
            this.iCustTrService = iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj req)
        {
            var res = await iCustTrService.AddCustAndCustAddr(req);
            return new JsonResult(new ResponseSuccessObj());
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

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetCustAllDataById(ReqGetCustAllDataObj req)
        //{

        //    var res = await iCustTrObService.GetCustAllDataById(req);
        //    return new JsonResult(res);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListCustAndCustAddr()
        {
            ResListCustAndCustAddrObj res = iCustTrObService.GetAllCustAndCustAddr().Result;
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByCustId(ReqByIdObj req)
        {
            var response = iCustTrObService.GetAllCustDataByCustId(req).Result;
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCust(ReqAddEditCustObj req)
        {
            await iCustTrService.AddEditCust(req);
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
