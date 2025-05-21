using AdIns.Core.Filter;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Foundation.DTO.Response.Generic;
using AdIns.Template.BusinessService.TransactionObjectService;
using AdIns.Template.Common;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Category;
using AdIns.Template.DTO.Request.CustomObj;
using AdIns.Template.DTO.Request.General;
using AdIns.Template.DTO.Request.OrderD;
using AdIns.Template.DTO.Request.Product;
using AdIns.Template.DTO.Request.RefAddr;
using AdIns.Template.DTO.Response.Cust;
using AdIns.Template.DTO.Response.Product;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductTrObService iProductTrObService;
        private readonly IProductTrService iProductTrService;
        private readonly WorkflowService iWorkflowService;
        private readonly NewWorkflowService iNewWorkflowService;

        public ProductController(IProductTrObService iProductTrObService, IProductTrService iProductTrService, WorkflowService iWorkflowService, NewWorkflowService iNewWorkflowService)
        {
            this.iProductTrObService = iProductTrObService; 
            this.iProductTrService = iProductTrService; 
            this.iWorkflowService = iWorkflowService;
            this.iNewWorkflowService = iNewWorkflowService;
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductId(ReqByIdObj req)
        {
            Product product = iProductTrObService.GetProductByProductId(req).Result;

            ResProductObj res = new ResProductObj()
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
            };

            return new JsonResult(res);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetProductByProductCode(ReqByCodeObj req)
        {
            Product product = iProductTrObService.GetProductByProductCode(req).Result;

            ResProductObj res = new ResProductObj()
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
            };

            return new JsonResult(res);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> CheckProductStock(ReqByIdObj req)
        //{
        //    int product = iProductTrObService.CheckProductStock(req).Result;

        //    return new JsonResult(product);
        //}
        
        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetListProductByCategoryId(ReqByIdObj req)
        {
            ResListProductByCategoryID response = iProductTrObService.GetListProductByCategoryId(req).Result;

            return new JsonResult(response);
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
        public async Task<JsonResult> DeleteProduct(ReqByCodeObj req)
        {
            await iProductTrService.DeleteProduct(req);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> DeleteProductRangeByListProductCode(ReqDeleteProductByListProductCode req)
        {
            await iProductTrService.DeleteProductRangeByListProductCode(req);

            return new JsonResult(new ResponseSuccessObj());
        }


        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> AddCategoryAndProduct(ReqAddCategoryAndListProductObj request)
        {
            await iProductTrService.AddCategoryAndProduct(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        //[Route("[action]")]
        //[HttpGet]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> GetAllProducts()
        //{
        //    await iProductTrObService.GetAllProducts();

        //    return new JsonResult(new ResponseSuccessObj());
        //}

        [Route("[action]")]
        [HttpGet]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetAllProducts()
        {
            ResListProductByCategoryID response = iProductTrObService.GetAllProducts().Result;

            return new JsonResult(response);
        }

        //[Route("[action]")]
        //[HttpPost]
        //[ValidateDTO]
        //[MapToApiVersion("1")]
        //[AllowAnonymous]
        //public async Task<JsonResult> CheckProductStock(ReqByIdObj req)
        //{
        //    ResCheckStockObj product = iProductTrObService.CheckProductStock(req).Result;
        //    ResCheckStockObj checkcustIdObj = new ResCheckStockObj()
        //    {
        //        IsStockAvailable = product.IsStockAvailable,
        //        OrderStat = product.OrderStat,
        //        Notes = product.Notes
        //    };
        //    return new JsonResult(checkcustIdObj);
        //}

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> EditProduct(ReqAddEditProductObj request)
        {
            await iProductTrService.EditProduct(request);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> GetOrderDetailByOrderNo(ReqByCodeObj req)
        {
            ResListOrderDetailByOrderNoObj response = iProductTrObService.GetOrderDetailByOrderNo(req).Result;

            return new JsonResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> CheckProductStock(ReqByIdObj req)
        {
            ResCheckStockObj product = iProductTrObService.CheckProductStock(req).Result;
            ResCheckStockObj checkcustIdObj = new ResCheckStockObj()
            {
                IsStockAvailable = product.IsStockAvailable,
            };
            return new JsonResult(checkcustIdObj);
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateProductStock(ReqUpdateProduct req)
        {
            RequestTaskModel requestTaskModel = new RequestTaskModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_UPDATE_PRODUCT_STOCK,
                TaskDefinitionKey = CommonConstant.TASK_DEFINITION_KEY_UPDATE_STOCK,
                IncludeAssignedTasks = true
            };

            TaskModel SingleTask = await iNewWorkflowService.GetSingleTask(requestTaskModel);

            ReqByCodeObj reqByCodeObj = new ReqByCodeObj()
            {
                Code = req.ProductCode,
            };

            Product currProduct = await iProductTrObService.GetProductByProductCode(reqByCodeObj);


            ReqAddEditProductObj reqUpdateProduct = new ReqAddEditProductObj()
            {
                ProductCode = req.ProductCode,
                ProductName = req.ProductName,
                Price = req.Price,
                Stock = req.Stock,
                CategoryId = currProduct.CategoryId,
            };

            await iProductTrService.EditProduct(reqUpdateProduct);
           
            CompleteTaskModel updateComplete = new CompleteTaskModel
            {
                TaskId = SingleTask.Id,
                ReturnValue = CommonConstant.USER_TASK_DONE
            };

            await iNewWorkflowService.CompleteTask(updateComplete);

            return new JsonResult(new ResponseSuccessObj());
        }

        [Route("[action]")]
        [HttpPost]
        [ValidateDTO]
        [MapToApiVersion("1")]
        [AllowAnonymous]
        public async Task<JsonResult> UpdateProductStockWf(ReqUpdateProduct request)
        {

            CreateInstanceModel createInstanceModel = new CreateInstanceModel()
            {
                ProcessKey = CommonConstant.PROCESS_KEY_UPDATE_PRODUCT_STOCK,
                OfficeCode = "HO",
                RoleCode = "SUPUSR",
                TransactionNo = Guid.NewGuid().ToString()
            };

            await iNewWorkflowService.CreateWorkflow(createInstanceModel);
            return new JsonResult(new ResponseSuccessObj());
        }
    }
}
