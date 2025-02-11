using AdIns.Core.Filter;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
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
    public class RefAddrController : ControllerBase
    {
        private readonly IRefAddrTrObService iRefAddrTrObService;
        private readonly IRefAddrTrService iRefAddrTrService;

        public RefAddrController(IRefAddrTrObService iRefAddrTrObService, IRefAddrTrService iRefAddrTrService)
        {
            this.iRefAddrTrObService = iRefAddrTrObService;
            this.iRefAddrTrService = iRefAddrTrService;
        }

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddress()
        {
            ResListRefAddrObj response = iRefAddrTrObService.GetRefAddress().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddressByCode(ReqByCodeObj req)
        {
            RefAddrObj response = iRefAddrTrObService.GetRefAddressByCode(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddress(ReqAddRefAddrObj request)
        {
            await iRefAddrTrService.AddRefAddress(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
