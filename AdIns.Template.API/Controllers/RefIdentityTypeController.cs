using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefIdentityType;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefIdentityType;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/RefIdentityType
    [ApiController]
    public class RefIdentityTypeController : ControllerBase
    {
        private readonly IRefIdentityTypeTrObService iRefIdentityTypeTrObService;
        private readonly IRefIdentityTypeTrService iRefIdentityTypeTrService;

        public RefIdentityTypeController(IRefIdentityTypeTrObService iRefIdentityTypeTrObService, IRefIdentityTypeTrService iRefIdentityTypeTrService)
        {
            this.iRefIdentityTypeTrObService = iRefIdentityTypeTrObService;
            this.iRefIdentityTypeTrService = iRefIdentityTypeTrService;
    }

        [Route("[action]")] // URL: /v1/RefIdentityType/GetRefIdentityTypeByRefIdentityTypeCode
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefIdentityTypeByRefIdentityTypeCode(ReqByCodeObj req)
        {
            RefIdentityType identity = iRefIdentityTypeTrObService.GetRefIdentityTypeByRefIdentityTypeCode(req).Result;
            ResRefIdentityTypeObj IdentityType = new ResRefIdentityTypeObj()
            {
                RefIdentityTypeId = identity.RefIdentityTypeId,
                IdentityTypeCode = identity.IdentityTypeCode,
                IdentityTypeName =  identity.IdentityTypeName
            };
            return new JsonResult(IdentityType);
        }

        [Route("[action]")] // URL: /v1/RefIdentityType/GetAllRefIdentityTypeList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefIdentityTypeList()
        {
            ResListRefIdentityTypeObj res = iRefIdentityTypeTrObService.GetAllRefIdentityTypeList().Result;
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/RefIdentityType/AddEditRefIdentityType
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefIdentityType(ReqAddEditRefIdentityTypeObj req)
        {
            await iRefIdentityTypeTrService.AddEditRefIdentityType(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")] // URL: /v1/RefIdentityType/DeleteRefIdentityType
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
                        StatusCode = customEx.CustomStatusCode,
                        Message = customEx.CustomMessage,
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
        }
    }
}
