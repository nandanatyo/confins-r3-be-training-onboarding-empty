using AdIns.Core.Filter;

using AdIns.Template.DataModel.Entities;

using AdIns.Template.DTO.Request.General;

using AdIns.Template.DTO.Request.OrderH;

using AdIns.Template.DTO.Response.Generic;

using AdIns.Template.DTO.Response.OrderD;

using AdIns.Template.Interface.TransactionObjectService;

using AdIns.Template.Interface.TransactionService;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers

{

    [ApiVersion("1")]

    [Route("x{X-Version:apiVersion}/[controller]")]

    [ApiController]

    public class OrderController : ControllerBase

    {


        public readonly IOrderTrService iOrderTrService;

        public readonly IOrderTrObService iOrderTrObService;

        public OrderController(IOrderTrService iOrderTrService, IOrderTrObService iOrderTrObService)

        {

            this.iOrderTrService = iOrderTrService;

            this.iOrderTrObService = iOrderTrObService;

        }

        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> AddOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)

        {

            OrderH newOrderH = await iOrderTrService.AddOrderHAndOrderD(req);

            return new JsonResult(new ResponseSuccessObj());

        }

        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> EditOrderHAndOrderD(ReqAddOrderHAndOrderDObj req)

        {

            OrderH newOrderH = await iOrderTrService.EditOrderHAndOrderD(req);

            return new JsonResult(new ResponseSuccessObj());

        }

        [Route("[action]")]

        [HttpPost]

        [ValidateDTO]

        [MapToApiVersion("1")]

        [AllowAnonymous]

        public async Task<JsonResult> GetOrderDetailsByOrderNo(ReqByCodeObj req)

        {

            ResListOrderDObj response = iOrderTrObService.GetOrderDetailsByOrderNo(req).Result;

            return new JsonResult(response);

        }

    }

}

