using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefBank;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] //Url :/v1/RefBank
    [ApiController]
    public class RefBankController : ControllerBase
    {
        private readonly IRefBankTrObService iRefBankTrObService;
        private readonly IRefBankTrService iRefBankTrService;

        public RefBankController(IRefBankTrObService iRefBankTrObService, IRefBankTrService iRefBankTrService)
        {
            this.iRefBankTrObService = iRefBankTrObService;
            this.iRefBankTrService = iRefBankTrService;
        }

        [Route("[action]")] // URL: /v1/RefBank/GetRefBankByRefBankName
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefBankByRefBankName(ReqByNameObj req)
        {
            RefBank bank = iRefBankTrObService.GetRefBankByRefBankName(req).Result;
            ResRefBankObj banks = new ResRefBankObj()
            {
               RefBankId = bank.RefBankId,
               BankName = bank.BankName,
               BankBranch = bank.BankBranch,
            };
            return new JsonResult(banks);
        }

        [Route("[action]")] // URL: /v1/RefBank/GetAllRefBankList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefBankList()
        {
            ResListRefBankObj res = iRefBankTrObService.GetAllRefBankList().Result;
            return new JsonResult(res);
        }

        [Route("[action]")] // URL: /v1/RefBank/AddEditRefBank
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefBank(ReqAddEditRefBankObj req)
        {
             await iRefBankTrService.AddEditRefBank(req);
             return new JsonResult(new ResponseSuccessObj());
         
            
        }

        [Route("[action]")] // URL: /v1/RefBank/DeleteRefBank
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefBank(ReqByNameObj req)
        {
            try
            {
                await iRefBankTrService.DeleteRefBank(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch (System.Exception ex)
            {
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        Message = customEx.Message,
                        StatusCode = customEx.CustomStatusCode
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
            


        }
    }
}
