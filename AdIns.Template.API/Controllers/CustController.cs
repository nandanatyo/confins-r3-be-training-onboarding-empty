using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Response.Customer;
using AdIns.Template.DTO.Response.Generic;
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
    public class CustController : Controller
    {
        private readonly ICustTrService icustTrService;
        private readonly ICustTrobService icustTrObService;

        public CustController(ICustTrService iCustTrService,
            ICustTrobService iCustTrobService)
        {
            this.icustTrObService = iCustTrobService;
            this.icustTrService = iCustTrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersionAttribute("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr
            (ReqAddCustandListCustAddrObj request)
        {
            await icustTrService.AddCustAndCustAddr(request);
            return new JsonResult(new ResponseSucessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersionAttribute("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj res = icustTrObService.GetCustAndCustAddrData().Result;
            return new JsonResult(res);

        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByCustId(ReqByIdObj req)
        {
            ResCustAndCustAddrObj response = iCustTrObService.GetAllCustDataByCustId(req).Result;

            return new JsonResult(response);
        }
    }
    }

