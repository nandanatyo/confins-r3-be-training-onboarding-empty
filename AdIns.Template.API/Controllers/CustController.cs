using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Wishlist;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ReqAddCustAndWishlistObj = AdIns.Template.DTO.Request.Cust.ReqAddCustAndWishlistForRabbitObj;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CustController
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
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            await iCustTrService.AddCustAndWishlistFanout(request);

            return new JsonResult(new ResponseSuccessObj());
        }

            [Route("action")]
            [HttpPost]
            [ValidateDTO]
            [MapToApiVersion("1")]
            [AllowAnonymous]
            public async Task<JsonResult> AddEditCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
            {
                await iCustTrService.AddEditCustAndCustAddr(request);
                return new JsonResult(new ResponseSuccesObj());
            }

            [Route("get")]
            [HttpPost]
            [MapToApiVersion("1")]
            [AllowAnonymous]
            public async Task<JsonResult> GetCustAndCustAddr()
            {
                ResListCustAndCustAddrObj result = await iCustTrObService.GetCustAndCustAddr();
                return new JsonResult(result);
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
        }
    }