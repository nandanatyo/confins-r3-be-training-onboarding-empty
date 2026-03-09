using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/Product
    [ApiController]
    public class CustAddrController : ControllerBase
    {
        private readonly ICustAddrTrObService iCustAddrTrObService;
        public CustAddrController(ICustAddrTrObService iCustAddrTrObService)
        {
            this.iCustAddrTrObService = iCustAddrTrObService;
        }
        [Route("[action]")] // URL: /v1/Product/GetProductByProductId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAddrByCustAddrId(ReqByIdObj req)
        {
            try
            {
                CustAddr custAddr = iCustAddrTrObService.GetCustAddrByCustAddrId(req).Result;
                return new JsonResult(custAddr);
            }
            catch (System.Exception ex)
            {
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode =  customEx.CustomStatusCode
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
            
        }
    }
}
