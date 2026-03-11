using AdIns.Core.Filter;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DTO.Request.Guest;
using System.Threading.Tasks;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Responses.RefZipcode;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]
    public class RefZipcodeController : ControllerBase
    {
        private readonly IRefZipcodeTrObService iRefZipcodeTrObService;

        public RefZipcodeController(IRefZipcodeTrObService iRefZipcodeTrObService)
        {
            this.iRefZipcodeTrObService = iRefZipcodeTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetZipcodeById(ReqByIdObj req)
        {
            RefZipcode zipcode = await iRefZipcodeTrObService.GetZipcodeById(req);
            ResRefZipcodeObj res = new ResRefZipcodeObj()
            {
                RefZipcodeId = zipcode.RefZipcodeId,
                Zipcode = zipcode.Zipcode,
                Kecamatan = zipcode.Kecamatan,
                Kelurahan = zipcode.Kelurahan,
                City = zipcode.City
            };
            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetAllZipcode()
        {
            ResListRefZipcodeObj res = await iRefZipcodeTrObService.GetAllZipcode();
            return new JsonResult(res);
        }
    }
}
