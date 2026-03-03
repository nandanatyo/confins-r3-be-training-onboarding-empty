using AdIns.Core.Filter;
using AdIns.Template.DTO.Request;
using AdIns.Template.DTO.Request.ref_addr;
using AdIns.Template.DTO.Response;
using AdIns.Template.Interface.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.WebAPI.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class RefAddrController : Controller
    {
        private readonly IRefAddrService iRefAddrService;

        public RefAddrController(IRefAddrService iRefAddrService)
        {
            this.iRefAddrService = iRefAddrService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddRefAddr(ReqAddRefAddr req)
        {
            await iRefAddrService.AddAsync(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        
    }
}