using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.category;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.Shipping;
using AdIns.Template.DTO.Response.category;
using AdIns.Template.DTO.Response.generic;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-version:apiVersion}/[controller]")]
    [ApiController]

    public class CategoryController : ControllerBase
    {
        private readonly ICategoryTrObService iCategoryTrObService;
        private readonly ICategoryTrService iCategoryTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public CategoryController(ICategoryTrObService iCategoryTrObService,
            ICategoryTrService iCategoryTrService,
            NewWorkflowService iNewWorkflowService,
            WorkflowService iWorkflowService)
        {
            this.iCategoryTrObService = iCategoryTrObService;
            this.iCategoryTrService = iCategoryTrService;
            this.iNewWorkflowService = iNewWorkflowService;
            this.iWorkflowService = iWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddCategory(ReqAddCategoryObj req)
        {
            await iCategoryTrService.AddCategory(req);
            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> GetCategoryByCategoryId(ReqByIdObj req)
        {
            ResCategoryObj response = await iCategoryTrObService.GetCategoryById(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCategories()
        {
            ResCategoryListObj response = iCategoryTrObService.GetAllCategories().Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllCategoriesByCategoryId(ReqByIdObj req)
        {
            ResCategoryListObj response = iCategoryTrObService.GetAllCategoriesByCategoryId(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda(ReqAddShippingObj request)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", request.OrderHId);
                WorkflowParameter.Add("ShippingStat", request.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                { // ntar pake constant ya, jangan di hardcode
                    ProcessKey = "Add_Shipping_CAM_RichardC",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(),
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);
                // tinggal di import aja si ini brok

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping added successfully",
                    Data = request
                })
                {
                    StatusCode = 200
                };
            }
            catch (Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occurred while processing the shipment",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }
    }
}
