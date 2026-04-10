using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/
    [ApiController]
    public class OrderDController : ControllerBase
    {
        public readonly IOrderDTrService iOrderDTrService;

        public OrderDController(IOrderDTrService iOrderDTrService)
        {
            this.iOrderDTrService = iOrderDTrService;
        }

        [Route("AddOrderHAndOrderD")] 
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)
        {
            try
            {
                var result = await iOrderDTrService.AddOrderHAndOrderD(req);
                return new JsonResult(result);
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

        [Route("DeleteOrderHAndOrderD")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> DeleteOrderHAndOrderD(ReqByCodeObj req)
        {
            try
            {
                await iOrderDTrService.DeleteOrderHAndOrderD(req);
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
