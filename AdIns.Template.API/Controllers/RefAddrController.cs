using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/RefAddr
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

        [Route("[action]")] // URL: /v1/RefAddr/GetRefAddrByRefAddrId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefAddrByRefAddrId(ReqByIdObj req)
        {
            RefAddr refAddr = iRefAddrTrObService.GetRefAddrByRefAddrId(req).Result;
            RefAddrObj res = new RefAddrObj()
            {
                RefAddrId = refAddr.RefAddrId,
                RefAddrCode = refAddr.RefAddrCode,
                RefAddrName = refAddr.RefAddrName,
            };
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/RefAddr/GetAllRefAddrList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefAddrList()
        {
            ResListRefAddrObj res = iRefAddrTrObService.GetAllRefAddrList().Result;
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/RefAddr/AddEditRefAddr
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefAddr(ReqAddEditRefAddrObj req)
        {
            await iRefAddrTrService.AddEditRefAddr(req);
            return new JsonResult(new ResponseSuccessObj());    
        }

        [Route("[action]")] // URL: /v1/RefAddr/AddEditRefAddr
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefAddr(ReqByIdObj req)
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
                        StatusCode = customEx.CustomStatusCode,
                        Message = customEx.CustomMessage
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
            
        }
    }
}
