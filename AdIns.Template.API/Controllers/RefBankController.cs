using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Request.RefBank;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.RefAddr;
using AdIns.Template.DTO.Response.RefBank;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/Product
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

        [Route("GetRefBankByRefBankId")] // URL: /v1/Product/GetRefAddrByRefAddrId
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetRefBankByRefBankId(ReqByIdObj req)
        {

            try
            {
                RefBank refBank = iRefBankTrObService.GetRefBankByRefBankId(req).Result;
                ResRefBankObj res = new ResRefBankObj()
                {
                    RefBankId = refBank.RefBankId,
                    BankName = refBank.BankName,
                    BankBranch = refBank.BankBranch,
                };

                return new JsonResult(res);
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

        [Route("GetAllRefBankList")] // URL: /v1/Product/GetAllCategoryList
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllRefBankList()
        {
            ResListRefBankObj res = iRefBankTrObService.GetAllRefBankList().Result;

            return new JsonResult(res);
        }

        [Route("AddEditRefBank")] // URL: /v1/Product/AddEditCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditRefBank(ReqAddEditRefBankObj req)
        {
            try
            {
                await iRefBankTrService.AddEditRefBank(req);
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

        [Route("DeleteRefBank")] // URL: /v1/Product/DeleteCategory
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteRefBank(ReqByIdObj req)
        {
            try
            {
                await iRefBankTrService.DeleteRefBank(req);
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
    }
}
