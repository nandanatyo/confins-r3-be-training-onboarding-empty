using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Order;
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
    public class OrderController : ControllerBase
    {
        private readonly IOrderDTrService iOrderTrService;
        private readonly IOrderTrObService iOrderTrObService;

        public OrderController(IOrderDTrService iOrderTrService,
            IOrderTrObService iOrderTrObService)
        {
            this.iOrderTrService = iOrderTrService;
            this.iOrderTrObService = iOrderTrObService;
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
                var result = await iOrderTrService.AddOrderHAndOrderD(req);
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
                await iOrderTrService.DeleteOrderHAndOrderD(req);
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

        [Route("GetListOrderDByCustId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListOrderDByCustId(ReqByIdObj req)
        {
            var listOrderD = await iOrderTrObService.GetListOrderDByCustId(req);
            return new JsonResult(listOrderD);
        }

        [Route("GetOrderDetailsByOrderNo")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDObj response = iOrderTrObService.GetOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);
        }

        [Route("GetOrderAndOrderDByOrderNo")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderAndOrderDByOrderNo(ReqByCodeObj req)
        {
            ResOrderObj response = iOrderTrObService.GetOrderAndOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);
        }
    }
}
