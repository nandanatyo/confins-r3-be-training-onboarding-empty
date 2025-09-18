using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Response.Shipping;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    //ini controller
    public class ShippingController : ControllerBase
    {
        public readonly IShippingTrObService iShippingTrObService;
        public readonly IShippingTrService iShippingTrService;

        public ShippingController(IShippingTrObService iShippingTrObService, IShippingTrService iShippingTrService)
        {
            this.iShippingTrObService = iShippingTrObService;
            this.iShippingTrService = iShippingTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetUpdateShippingByShippingId(ReqByIdObj req)
        {
            Shipping shipping = iShippingTrObService.GetUpdateShippingByShippingId(req).Result;

            ResShippingObj res = new ResShippingObj()
            {
                ShippingId = shipping.ShippingId,
                OrderHId = shipping.OrderHId,
                ShippingDt = shipping.ShippingDt,
                ReceiverName = shipping.ReceiverName,
                ShippingStat = shipping.ShippingStat,
            };

            return new JsonResult(res);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetShippingByShippingDt(ReqByShippingDt req)
        //{
        //    await iShippingTrObService.GetShippingByShippingDt(req);

        //    return new JsonResult(new ResponseSuccessObj());
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetShippingByShippingDt(ReqByShippingDtObj req)
        {
            Shipping shipping = iShippingTrObService.GetShippingByShippingDt(req).Result;

            ResShippingObj res = new ResShippingObj()
            {
                ShippingId = shipping.ShippingId,
                OrderHId = shipping.OrderHId,
                ShippingDt = shipping.ShippingDt,
                ReceiverName = shipping.ReceiverName,
                ShippingStat = shipping.ShippingStat,
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditShipping(ReqAddEditShippingObj req)
        {
            await iShippingTrService.AddEditShipping(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShipping(ReqAddShippingObj request)
        {
            await iShippingTrService.AddShipping(request);

            return new JsonResult(new ResponseSuccessObj());
        }        
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingFromIntegration(ReqAddShippingObj request)
        {
            await iShippingTrService.AddOrderShipping(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteShipping(ReqByShippingDtObj req)
        {
            await iShippingTrService.DeleteShipping(req);

            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListTop10Shippings()
        {
            ResListShippingObj shipping = iShippingTrObService.GetListTop10Shippings().Result;

            return new JsonResult(shipping);
        } 

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateShippingStats(string stats)
        {
            await iShippingTrService.UpdateShippingStats(stats);

            return new JsonResult(new ResponseSuccessObj());
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> AddShippingForBatch(ReqAddShippingObj request)
        //{
        //    await iShippingTrService.AddShippingForBatch(request);

        //    return new JsonResult(new ResponseSuccessObj());
        //}
    }
}
