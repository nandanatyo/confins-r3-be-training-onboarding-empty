using AdIns.Core.Filter;
using AdIns.DataModel.Rule;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.BusinessService.TransactionService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Request.Cust;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Response.Category;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.DTO.Rule.Request.Cust;
using AdIns.Template.DTO.Rule.Response.Cust;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    //Ini Cust Controller
    public class CustController : ControllerBase
    {
        private readonly ICustTrObService iCustTrObService;
        private readonly ICustTrService iCustTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;
        public CustController(ICustTrObService iCustTrObService, ICustTrService iCustTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iCustTrObService = iCustTrObService;
            this.iCustTrService = iCustTrService;
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]//s
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustId(ReqByIdObj req)
        {
            Cust response = iCustTrObService.GetCustByCustId(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAddrByCustId(ReqByIdObj req)
        {
            CustAddr response = iCustTrObService.GetCustAddrByCustId(req).Result;

            return new JsonResult(response);
        }


        //[Route("GetCustByCustId")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("2")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetCustByCustIdV2(ReqByIdObj req)
        //{
        //    ResCustObj response = iCustTrObService.GetCustByCustId(req).Result;

        //    return new JsonResult(response);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustIdForUpdate(ReqByIdObj req)
        {
            Cust response = iCustTrObService.GetCustByCustIdForUpdate(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustGenderByCustId(ReqByIdObj req)
        {
            Cust cust = iCustTrObService.GetCustGenderByCustId(req).Result;
            ResCustObj res = new ResCustObj()
            {
                Gender = cust.Gender,
            };
            return new JsonResult(res);
        }
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustDataByRefIdentityTypeId(ReqByIdObj req)
        {
            ResListCustObj response = iCustTrObService.GetAllCustDataByRefIdentityTypeId(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustFullName(ReqByNameObj req)
        {
            Cust cust = iCustTrObService.GetCustByCustFullName(req).Result;

            ResCustObj res = new ResCustObj()
            {
                CustId = cust.CustId,
                CustFullName = cust.CustFullName,
                Dob = cust.Dob,
                IdNo = cust.IdNo,
                Gender = cust.Gender,
                IsMarried = cust.IsMarried,
                RefIdentityTypeId = cust.RefIdentityTypeId
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            
            Cust custData = await iCustTrService.AddCustAndCustAddr(request);

            Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
            WorkflowParameter.Add("Cust", new { CustId = custData.CustId });

            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_CUST_DISCOUNT_MANAGEMENT,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = custData.IdNo,
                WorkflowParameters = WorkflowParameter
            };

            await iNewWorkflowService.CreateWorkflow(createInstanceModel);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditCustAndCustAddr(ReqAddCustAndListCustAddrObj request)
        {
            await iCustTrService.EditCustAndCustAddr(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndCustAddrData()
        {
            ResListCustAndCustAddrObj response = iCustTrObService.GetCustAndCustAddrData().Result;

            return new JsonResult(response);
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

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustByCustIdNo(ReqByIdNoObj req)
        {
            Cust response = iCustTrObService.GetCustByCustIdNo(req).Result;

            ResCustObj resCustObj = new ResCustObj()
            {
                CustId = response.CustId,
                CustFullName = response.CustFullName,
                Dob = response.Dob,
                BankName = response.BankName,
                BankBranch = response.BankBranch,
                BankAccountNo = response.BankAccountNo,
                IdNo = response.IdNo,
                Gender = response.Gender,
                IsMarried = response.IsMarried,
                RefIdentityTypeId = response.RefIdentityTypeId
            };

            return new JsonResult(resCustObj);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCustAddrByCustId(ReqByIdObj req)
        {
            ResCustAndCustAddrObj response = iCustTrObService.GetAllCustAddrByCustId(req).Result;

            return new JsonResult(response);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> CheckCustomerGenderRule(ReqByIdObj req)
        //{
        //    await iCustTrService.CheckCustomerGenderRule(req);

        //    return new JsonResult(new ResponseSuccessObj());
        //}

        [Route("[action]")] //atau [Route("CheckCustomerGenderRule")]
        [MapToApiVersion("1")]
        [HttpPost]
        public async Task<JsonResult> CheckCustomerGenderRule(ReqByIdObj req)
        {
            ResCustGenderRuleObj responseCheckCustGenderObj = await iCustTrService.CheckCustomerGenderRule(req);
            ResponseCustGenderRuleObj resCheckGenderRuleObj = new ResponseCustGenderRuleObj()
            {
                Gender = responseCheckCustGenderObj.Gender,
                BankName = responseCheckCustGenderObj.BankName
            };
            return new JsonResult(resCheckGenderRuleObj);
        }

        [Route("[action]")] 
        [MapToApiVersion("1")]
        [HttpPost]
        public async Task<JsonResult> CheckCustomerFamilyRule(ReqByIdObj req)
        {
            ResListCustFamilyRuleObj responseCheckCustGenderObj = await iCustTrService.CheckCustomerFamilyRule(req);
            ResponseListCustFamilyRuleObj resCheckFamilyRuleObj = new ResponseListCustFamilyRuleObj()
            {
                familyCategoryObj = responseCheckCustGenderObj.familyCategoryObj ,
            };
            return new JsonResult(resCheckFamilyRuleObj);
        }

        [Route("[action]")]
        [MapToApiVersion("1")]
        [HttpPost]
        public async Task<JsonResult> CheckSellingRate(ReqByIdObj req)
        {
            ResCheckSellingRateObj responseSellingRateObj = await iCustTrService.CheckSellingRate(req);
            return new JsonResult(responseSellingRateObj);
        } 

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckCustIdNo(ReqByIdObj req)
        {
            ResCheckIdNoObj cust = iCustTrObService.CheckCustIdNo(req).Result;
            ResCheckIdNoObj checkcustIdObj = new ResCheckIdNoObj()
            {
                IsValid = cust.IsValid,
                OrderStat = cust.OrderStat,
                Notes = cust.Notes
            };
            return new JsonResult(checkcustIdObj);
        }

        [Route("[action]")]
        [MapToApiVersion("1")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> CheckNegativeCustomer(ReqByIdObj req)
        {
            ResCheckIdNoObj responseCheckNegativeCustomerObj = await iCustTrService.CheckNegativeCustomer(req);
            ResCheckIdNoObj resNegativeCustomerRuleObj = new ResCheckIdNoObj()
            {
                IsValid = responseCheckNegativeCustomerObj.IsValid,
                OrderStat = responseCheckNegativeCustomerObj.OrderStat,
                Notes = responseCheckNegativeCustomerObj.Notes,
            };
            return new JsonResult(resNegativeCustomerRuleObj);
        }

        [Route("[action]")]
        [MapToApiVersion("1")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> EvaluateCustomerDiscount(ReqByIdObj req)
        {
            ResCustDiscountObj responseCustomerDiscountRuleObj = await iCustTrService.EvaluateCustomerDiscount(req);
            ResCustDiscountObj resCustomerDiscountRuleObj = new ResCustDiscountObj()
            {
                DiscountValue = responseCustomerDiscountRuleObj.DiscountValue
            };

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustDiscount(ReqCustDiscObj req)
        {
            await iCustTrService.AddCustDiscount(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [MapToApiVersion("1")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<JsonResult> CheckSellingRateByJob(RequestCheckSellingRateByJobObj req)
        {
            ResCheckSellingRateObj responseCheckSellingRateByJob = await iCustTrService.CheckSellingRateByJob(req);
            ResCheckSellingRateObj resCheckSellingRateByJob = new ResCheckSellingRateObj()
            {
                SellingRate = responseCheckSellingRateByJob.SellingRate
            };

            return new JsonResult(new ResponseSuccessObj());
        }



        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> RabbitMqHandler(IntegrationRabbitMqHandlerObj req)
        //{
        //    ResCustObj cust = JsonConvert.DeserializeObject<ResCustObj>(req.Payload);

        //    ReqAddEditCustObj request = new ReqAddEditCustObj
        //    {
        //        CustFullName = cust.CustFullName,
        //        Dob = cust.Dob,
        //        BankName = cust.BankName,
        //        BankBranch = cust.BankBranch,
        //        BankAccountNo = cust.BankAccountNo,
        //        IdNo = cust.IdNo,
        //        Gender = cust.Gender,
        //        IsMarried = cust.IsMarried,
        //        RefIdentityTypeId = cust.RefIdentityTypeId
        //    };

        //    await iCustTrService.AddEditCust(request);

        //    return new JsonResult(new ResponseSuccessObj());
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddEditCust(ReqAddEditCustObj req)
        {
            await iCustTrService.AddEditCust(req);

            return new JsonResult(new ResponseSuccessObj());
        }        

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetCustAndWishlistDataByCustName(ReqByNameObj req)
        {
            ReqGetCustAndWishlistDataByCustName response = iCustTrObService.GetCustAndWishlistDataByCustName(req).Result;

            return new JsonResult(response);
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndWishlist(ReqAddCustAndWishlistObj request)
        {
            await iCustTrService.AddCustAndWishlist(request);

            return new JsonResult(new ResponseSuccessObj());
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCustAndWishlistFanout(ReqAddCustAndWishlistObj request)
        {
            await iCustTrService.AddCustAndWishlistFanout(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        //API from integration

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        public async Task<JsonResult> AddCustAndWishlistFromIntegration(ReqAddCustAndWishlistObj request)
        {
            Console.WriteLine("Masuk API Controller AddCustAndWishlistFromIntegration");
            await iCustTrService.AddCustAndWishlistFromIntegration(request);

            return new JsonResult(new ResponseSuccessObj());
        }
    }

}
