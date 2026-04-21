using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefFamilyRelation;
using AdIns.Template.DTO.Request.RefTaxScheme;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.DTO.Response.RefTaxScheme;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/
    [ApiController]
    public class RefTaxSchemeController : ControllerBase
    {
        public readonly IRefTaxSchemeTrService iRefTaxSchemeTrService;
        public readonly IRefTaxSchemeTrObService iRefTaxSchemeTrObService;

        public RefTaxSchemeController(IRefTaxSchemeTrService iRefTaxSchemeTrService, IRefTaxSchemeTrObService iRefTaxSchemeTrObService)
        {
            this.iRefTaxSchemeTrService = iRefTaxSchemeTrService;
            this.iRefTaxSchemeTrObService = iRefTaxSchemeTrObService;
        }

        [Route("AddRefTaxScheme")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefTaxScheme(ReqAddRefTaxSchemeObj req)
        {
            try
            {
                await iRefTaxSchemeTrService.AddRefTaxScheme(req);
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
                throw;
            }
        }

        [Route("DeleteRefTaxScheme")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefTaxScheme(ReqByIdObj req)
        {
            try
            {
                await iRefTaxSchemeTrService.DeleteRefTaxScheme(req);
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
                throw;
            }
        }

        [Route("GetRefTaxSchemeById")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefTaxSchemeByTaxSchemeId(ReqByIdObj req)
        {
            try
            {
                ResRefTaxSchemeObj res = await iRefTaxSchemeTrObService.GetRefTaxSchemeByTaxSchemeId(req);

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
                throw;
            }
        }

        [Route("GetRefTaxSchemeByStatus")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefTaxSchemeByStatys(ReqByCodeObj req)
        {
            try
            {
                ResRefTaxSchemeObj res = await iRefTaxSchemeTrObService.GetRefTaxSchemeByStatus(req);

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
                throw;
            }
        }

        [Route("GetAllRefTaxScheme")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefTaxScheme()
        {
            ResListRefTaxSchemeObj res = iRefTaxSchemeTrObService.GetAllRefTaxScheme().Result;

            return new JsonResult(res);
        }
    }
}
