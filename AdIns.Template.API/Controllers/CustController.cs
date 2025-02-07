using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Core.Filter;
using System.Threading.Tasks;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.Interface.TransactionService;
using System;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Response.Product;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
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
        public async Task<JsonResult> GetCustAddrByCustId(ReqByIdObj req)
        {
            CustAddr response = iCustTrObService.GetCustAddrByCustId(req).Result;

            return new JsonResult(response);
        }


        //[Route("GetCustByCustId")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("2")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetCustByCustIdV2(ReqByIdObj req)
        //{
        //    ResCustObj response = iCustTrObService.GetCustByCustId(req).Result;

        //    return new JsonResult(response);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustIdForUpdate(ReqByIdObj req)
        {
            Cust response = iCustTrObService.GetCustByCustIdForUpdate(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req)
        {
            ResListCusObj response = iCustTrObService.GetAllCustDataByRefIdentityTypeId(req).Result;

            return new JsonResult(response);
        }


        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetCustByCustFullName(ReqByNameObj req)
        //{
        //    Cust cust = iCustTrObService.GetCustByCustFullName(req).Result;

        //    ResCustObj res = new ResCustObj()
        //    {
        //        CustId = cust.CustId,
        //        CustFullName = cust.CustFullName,
        //        Dob = cust.Dob,
        //        IdNo = cust.IdNo,
        //        Gender = cust.Gender,
        //        IsMarried = cust.IsMarried,
        //        RefIdentityTypeId = cust.RefIdentityTypeId
        //    };

        //    return new JsonResult(res);
        //}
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
        public async Task<JsonResult> EditCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            await iCustTrService.EditCustAndCustAddr(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj response = iCustTrObService.GetCustAndCustAddrData().Result;

            return new JsonResult(response);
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
        public async Task<JsonResult> GetAllCustAddrByCustId(ReqByIdObj req)
        {
            ResCustAndCustAddrObj response = iCustTrObService.GetAllCustAddrByCustId(req).Result;

            return new JsonResult(response);
        }
    }

}
