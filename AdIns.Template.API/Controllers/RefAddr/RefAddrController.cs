using System;
using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Category;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Response.General;

namespace AdIns.Template.API.Controllers.RefAddr
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/controller")]
    [ApiController]
    public class RefAddrController: ControllerBase
	{
		private readonly IRefAddrTrObjService iRefAddrTrObjService;
		private readonly IRefAddrTrService iRefAddrTrService;

		public RefAddrController (IRefAddrTrObjService _iRefAddrTrObjService, IRefAddrTrService _iRefAddrTrService)
		{
			this.iRefAddrTrObjService = _iRefAddrTrObjService;
			this.iRefAddrTrService = _iRefAddrTrService;
		}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddrObj request)
        {
            await iRefAddrTrService.AddRefAddr(request);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}

