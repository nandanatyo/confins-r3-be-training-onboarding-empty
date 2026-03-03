//using AdIns.Core.Filter;
//using AdIns.Template.BusinessService.TransactionService;
//using AdIns.Template.DTO.Request.General;
//using AdIns.Template.DTO.Request.OrderH;
//using AdIns.Template.DTO.Response.Generic;
//using AdIns.Template.Interface.TransactionObjectService;
//using AdIns.Template.Interface.TransactionService;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Threading.Tasks;

//namespace AdIns.Template.API.Controllers
//{
//    [ApiVersion("1")]
//    [Route("x{X-Version:apiVersion}/[controller]")]
//    [ApiController]

//    public class OrderHController : Controller
//    {
//        private readonly IOrderHTrObService iOrderHTrObService;
//        private readonly IOrderTrService iOrderHTrService;
//        public OrderHController(IOrderHTrObService iOrderHTrObService, IOrderTrService iOrderTrService)
//        {
//            this.iOrderHTrObService = iOrderHTrObService;
//            this.iOrderHTrService = iOrderTrService;
//        }
//        [Route("[action]")]
//        [HttpPost]
//        [ValidateDTO]
//        [MapToApiVersion("1")]
//        [AllowAnonymous]
//        public async Task<JsonResult> AddOrderHByOrderNo(ReqAddOrderHObj req)
//        {
//            await iOrderHTrService.AddOrderH(req);
//            return new JsonResult(new ResponseSuccessObj());
//        }
//    }
//}
