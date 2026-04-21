using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefFamilyRelation;
using AdIns.Template.DTO.Request.RefZipcode;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefFamilyRelation;
using AdIns.Template.DTO.Response.RefZipcode;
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
    public class RefZipcodeController : ControllerBase
    {
        public readonly IRefZipcodeTrService iRefZipcodeTrService;
        public readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public RefZipcodeController(IRefZipcodeTrService iRefZipcodeTrService, IRefZipcodeTrObService iRefZipcodeTrObService)
        {
            this.iRefZipcodeTrService = iRefZipcodeTrService;
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
        }

        [Route("AddRefZipcode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefZipcode(ReqAddRefZipcodeObj req)
        {
            try
            {
                await iRefZipcodeTrService.AddRefZipcode(req);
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

        [Route("DeleteRefZipcode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefZipcodeById(ReqByIdObj req)
        {
            try
            {
                await iRefZipcodeTrService.DeleteRefZipcodeById(req);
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

        [Route("GetRefZipcodeById")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefZipcodeByRefZipcodeId(ReqByIdObj req)
        {
            try
            {
                ResRefZipcodeObj res = await iRefZipcodeTrObService.GetRefZipcodeByRefZipcodeId(req);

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

        [Route("GetRefZipcodeByZipcode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefZipcodeByZipcode(ReqByCodeObj req)
        {
            try
            {
                ResRefZipcodeObj res = await iRefZipcodeTrObService.GetRefZipcodeByZipcode(req);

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

        [Route("GetAllRefZipcode")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefZipcode()
        {
            ResListRefZipcodeObj res = iRefZipcodeTrObService.GetAllRefZipcode().Result;

            return new JsonResult(res);
        }
    }
}
