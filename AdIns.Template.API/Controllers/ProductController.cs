using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Template.DTO.Request.general;
using AdIns.Template.DTO.Request.product;
using AdIns.Template.DTO.Response;
using AdIns.Template.DTO.Response.product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("x{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly IProductTrService iProductTrService;
        private readonly IProductTrObService iProductTrObService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ProductController(IProductTrService iProductTrService, IProductTrObService iProductTrObService, NewWorkflowService iNewWorkflowService)
        {
            this.iProductTrService = iProductTrService;
            this.iProductTrObService = iProductTrObService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]

        public async Task<JsonResult> AddEditProduct(ReqAddEditProductObj req)
        {
            await iProductTrService.AddEditProduct(req);
            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProductsPost()
        {
            ResListProductByCategoryID response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            var response = await iProductTrObService.GetProductByProductCode(req);
            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddShippingForCamunda(ReqAddShippingObj req)
        {
            try
            {
                Dictionary<string, object> WorkflowParameter = new Dictionary<string, object>();
                WorkflowParameter.Add("OrderHId", req.OrderHId);
                WorkflowParameter.Add("ShippingStat", req.ShippingStat);

                CreateInstanceModel createInstanceModel = new CreateInstanceModel()
                {
                    ProcessKey = "Add_Shipping_CAM_Nathan",
                    OfficeCode = "HO",
                    RoleCode = "SUPUSR",
                    TransactionNo = System.Guid.NewGuid().ToString(), 
                    WorkflowParameters = WorkflowParameter
                };
                await iNewWorkflowService.CreateWorkflow(createInstanceModel);

                return new JsonResult(new
                {
                    Success = true,
                    Message = "Shipping added successfully",
                    Data = req
                })
                {
                    StatusCode = 200
                };
            }
            catch(Exception ex)
            {
                return new JsonResult(new
                {
                    Success = false,
                    Message = "An error occurred while processing the order.",
                    Error = ex.Message
                })
                {
                    StatusCode = 500
                };
            }
        }   
    }
}
