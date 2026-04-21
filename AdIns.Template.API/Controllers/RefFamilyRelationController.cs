using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefFamilyRelation;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefFamilyRelation;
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
    public class RefFamilyRelationController : ControllerBase
    {
        public readonly IRefFamilyRelationTrObService iRefFamilyRelationTrObService;
        public readonly IRefFamilyRelationTrService iRefFamilyRelationTrService;

        public RefFamilyRelationController(IRefFamilyRelationTrObService iRefFamilyRelationTrObService, IRefFamilyRelationTrService iRefFamilyRelationTrService)
        {
            this.iRefFamilyRelationTrObService = iRefFamilyRelationTrObService;
            this.iRefFamilyRelationTrService = iRefFamilyRelationTrService;
        }

        [Route("AddRefFamilyRelation")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefFamilyRelation(ReqAddRefFamilyRelationObj req)
        {
            try
            {
                await iRefFamilyRelationTrService.AddRefFamilyRelation(req);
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

        [Route("DeleteRefFamilyRelation")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefFamilyRelation(ReqByIdObj req) 
        {
            try
            {
                await iRefFamilyRelationTrService.DeleteRefFamilyRelation(req);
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

        [Route("GetRefFamilyRelationById")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefFamilyRelationByFamilyRelationId(ReqByIdObj req)
        {
            try
            {
                ResRefFamilyRelationObj res = await iRefFamilyRelationTrObService.GetRefFamilyRelationByFamilyRelationId(req);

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

        [Route("GetAllRefFamilyRelation")] 
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefFamilyRelation()
        {
            ResListRefFamilyRelationObj res = iRefFamilyRelationTrObService.GetAllRefFamilyRelation().Result;

            return new JsonResult(res);
        }
    }
}
