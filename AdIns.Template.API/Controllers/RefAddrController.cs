using AdIns.Core.Filter;
using AdIns.Core.GenericApi.Dto;
using AdIns.DataModel.Generic;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/Product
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

        [Route("GetRefAddrByRefAddrId")] // URL: /v1/Product/GetRefAddrByRefAddrId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddrByRefAddrId(ReqByIdObj req)
        {

            try
            {
                RefAddr refAddr = iRefAddrTrObService.GetRefAddrByRefAddrId(req).Result;
                ResRefAddrObj res = new ResRefAddrObj()
                {
                    RefAddrId = refAddr.RefAddrId,
                    RefAddrCode = refAddr.RefAddrCode,
                    RefAddrName = refAddr.RefAddrName,
                };

                return new JsonResult(res);
            }
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }
        }

        [Route("GetAllRefAddrList")] // URL: /v1/Product/GetAllCategoryList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefAddrList()
        {
            ResListRefAddrObj res = iRefAddrTrObService.GetAllRefAddrList().Result;

            return new JsonResult(res);
        }

        [Route("GetListKeyValueRefAddressKeyValue")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListKeyValueRefAddressKeyValue()
        {
            List<KeyValueObj> listKeyValueObj = await iRefAddrTrObService.GetListKeyValueRefAddressKeyValue();
            ResponseGenericListObj response = new ResponseGenericListObj();
            response.ReturnObject = listKeyValueObj;
            return new JsonResult(response);
        }

        [Route("AddEditRefAddr")] // URL: /v1/Product/AddEditCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefAddr(ReqAddEditRefAddrObj req)
        {
            try
            {
                await iRefAddrTrService.AddEditRefAddr(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }

        }

        [Route("DeleteRefAddr")] // URL: /v1/Product/DeleteCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefAddr(ReqByCodeObj req)
        {
            try
            {
                await iRefAddrTrService.DeleteRefAddr(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    {
                        StatusCode = int.Parse(customEx.CustomStatusCode)
                    };
                }
                throw ex;
            }
        }
    }
}
