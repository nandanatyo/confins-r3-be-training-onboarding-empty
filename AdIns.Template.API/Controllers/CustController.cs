using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;

using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{

    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class CustController : ControllerBase
    {
        public readonly ICustTrService iCustTrService;
        public readonly ICustTrObService iCustTrObService;
        public CustController(ICustTrService iCustTrService,ICustTrObService iCustTrObService)
        {
            this.iCustTrService = iCustTrService;
            this.iCustTrObService = iCustTrObService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCustAndCustAddr(ReqAddCustAndCustAddrObj req)
        {
            try
            {
                Cust result = await iCustTrService.AddEditCustAndCustAddr(req);
                return new JsonResult(result);
            }
            catch (System.Exception ex)
            {
                if (ex.InnerException is AdInsCustomException customEx)
                {
                    return new JsonResult(new
                    {
                        StatusCode = customEx.CustomStatusCode,
                        Message = customEx.Message,
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                    
                }
                throw ex;
            }
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteCustAndCustAddr(ReqByCodeObj req)
        {
            try
            {
                await iCustTrService.DeleteCustAndCustAddr(req);
                return new JsonResult(new ResponseSuccessObj());
            }
            catch (System.Exception ex)
            {
                if(ex.InnerException is AdInsCustomException customEx)
                {
                    new JsonResult(new
                    {
                        StatusCode = customEx.CustomStatusCode,
                        Message = customEx.Message,
                    })
                    { StatusCode = int.Parse(customEx.CustomStatusCode) };
                }
                throw ex;
            }
            
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustFullName(ReqByCodeObj req)
        {

            try
            {
                Cust cust = iCustTrObService.GetCustByCustFullName(req).Result;
                ResCustObj customer = new ResCustObj()
                {
                    CustId = cust.CustId,
                    CustFullName = cust.CustFullName,
                    Dob = cust.Dob,
                    BankName = cust.BankName,
                    BankBranch = cust.BankBranch,
                    BankAccountNo = cust.BankAccountNo,
                    Id_No = cust.Id_No,
                    Gender = cust.Gender,
                    IsMarried = cust.IsMarried,
                    RefIdentityType = cust.RefIdentityTypeId
                };
                return new JsonResult(customer);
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
