using AdIns.Core.Filter;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Order;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.CustomObj;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-version:apiVersion}/[controller]")] // URL: /v1/
    [ApiController]
    public class CustController : ControllerBase
    {
        public readonly ICustAddrTrObService iCustAddrTrObService;
        public readonly ICustAddrTrService iCustAddrTrService;

        public CustController(ICustAddrTrObService iCustAddrTrObService, ICustAddrTrService iCustAddrTrService)
        {
            this.iCustAddrTrObService = iCustAddrTrObService;
            this.iCustAddrTrService = iCustAddrTrService;
        }

        [Route("AddEditCustomer")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCustomer(ReqAddCustAndCustAddrObj req)
        {
            try
            {
                var result = await iCustAddrTrService.AddEditCustAndCustAddr(req);
                return new JsonResult(result);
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

        [Route("DeleteCustAndCustAddr")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteCustAndCustAddr(ReqByCodeObj req)
        {
            try
            {
                await iCustAddrTrService.DeleteCustAndCustAddr(req);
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

        [Route("GetCustByCustId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustId(ReqByIdObj req)
        {
            try
            {

                Cust cust = iCustAddrTrObService.GetCustByCustId(req).Result;
                List<CustAddrObj> newList = iCustAddrTrObService.GetAllCustAddrListByCustId(req).Result.ListCustAddr;

                ResCustObj res = new ResCustObj()
                {
                    CustId = cust.CustId,
                    CustFullName = cust.CustFullName,
                    Dob = cust.Dob,
                    RefIdentityTypeId = cust.RefIdentityTypeId,
                    BankName = cust.BankName,
                    BankBranch = cust.BankBranch,
                    BankAccountNo = cust.BankAccountNo,
                    IdNo = cust.IdNo,
                    Gender = cust.Gender,
                    IsMarried = cust.IsMarried,
                    ListCustAddr = newList //(System.Collections.Generic.List<CustAddrObj>)cust.CustAddrs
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

        [Route("GetCustByIdNo")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByIdNo(ReqByCodeObj req)
        {
            try
            {
                Cust cust = iCustAddrTrObService.GetCustByIdNo(req).Result;
                ReqByIdObj newId = new ReqByIdObj() { id = cust.CustId };
                List<CustAddrObj> newList = iCustAddrTrObService.GetAllCustAddrListByCustId(newId).Result.ListCustAddr;
                ResCustObj res = new ResCustObj()
                {
                    CustId = cust.CustId,
                    CustFullName = cust.CustFullName,
                    Dob = cust.Dob,
                    RefIdentityTypeId = cust.RefIdentityTypeId,
                    BankName = cust.BankName,
                    BankBranch = cust.BankBranch,
                    BankAccountNo = cust.BankAccountNo,
                    IdNo = cust.IdNo,
                    Gender = cust.Gender,
                    IsMarried = cust.IsMarried,
                    ListCustAddr = newList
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

        [Route("GetAllCustList")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustList()
        {
            ResListCustObj res = iCustAddrTrObService.GetAllCustList().Result;

            return new JsonResult(res);
        }

        [Route("GetAllCustAddrListByCustId")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustAddrListByCustId(ReqByIdObj req)
        {
            ResListCustAddrObj res = iCustAddrTrObService.GetAllCustAddrListByCustId(req).Result;

            return new JsonResult(res);
        }
    }
}
