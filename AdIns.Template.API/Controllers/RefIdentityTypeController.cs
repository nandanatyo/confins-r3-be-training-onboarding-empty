using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.RefIdentityType;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.DTO.Response.RefIdentityType;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/Product
    [ApiController]
    public class RefIdentityTypeController : ControllerBase
    {
        private readonly IRefIdentityTypeTrObService iRefIdentityTypeTrObService;
        private readonly IRefIdentityTypeTrService iRefIdentityTypeTrService;

        public RefIdentityTypeController (
            IRefIdentityTypeTrObService iRefIdentityTypeTrObService,
            IRefIdentityTypeTrService iRefIdentityTypeTrService
            )
        {
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
            this.iRefIdentityTypeTrService = iRefIdentityTypeTrService;
        }

        [Route("GetIdentityTypeByIdentityTypeId")] // URL: /v1/Product/GetRefAddrByRefAddrId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetIdentityTypeByIdentityTypeId(ReqByIdObj req)
        {

            try
            {
                RefIdentityType refIdentityType = iRefIdentityTypeTrObService.GetRefIdentityTypeByRefIdentityTypeId(req).Result;
                ResRefIdentityTypeObj res = new ResRefIdentityTypeObj()
                {
                    RefIdentityTypeId = refIdentityType.RefIdentityTypeId,
                    IdentityTypeCode = refIdentityType.RefIdentityTypeCode,
                    IdentityTypeName = refIdentityType.RefIdentityTypeName,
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

        [Route("GetAllRefIdentityTypeList")] // URL: /v1/Product/GetAllCategoryList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefIdentityTypeList()
        {
            ResListRefIdentityTypeObj res = iRefIdentityTypeTrObService.GetAllRefIdentityTypeList().Result;

            return new JsonResult(res);
        }

        [Route("AddEditRefIdentityType")] // URL: /v1/Product/AddEditCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefIdentityType(ReqAddEditRefIdentityTypeObj req)
        {
            try
            {
                await iRefIdentityTypeTrService.AddEditRefIdentityType(req);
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

        [Route("DeleteRefIdentityType")] // URL: /v1/Product/DeleteCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefIdentityType(ReqByCodeObj req)
        {
            try
            {
                await iRefIdentityTypeTrService.DeleteRefIdentityType(req);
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
